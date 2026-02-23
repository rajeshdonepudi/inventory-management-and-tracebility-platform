using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.CycleCounts.Commands.RecordCycleCount
{
    public class RecordCycleCountCommandHandler : IRequestHandler<RecordCycleCountCommand, Guid>
    {
        private readonly IMTPDbContext _context;

        public RecordCycleCountCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(RecordCycleCountCommand request, CancellationToken cancellationToken)
        {
            var existing = await _context.CycleCounts
                .FirstOrDefaultAsync(c => c.CountReference == request.CountReference, cancellationToken);
            if (existing != null) return existing.Id;

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var cycleCount = new CycleCount
            {
                Id = Guid.NewGuid(),
                CountReference = request.CountReference,
                LocationId = request.LocationId,
                Status = CycleCountStatusEnum.Completed, // Immediate completion for now
                CreatedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow,
                CreatedBy = "IMTP_Warehouse_User"
            };

            foreach (var itemDto in request.Items)
            {
                var inventoryItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == itemDto.ProductId && i.LocationId == request.LocationId, cancellationToken);

                if (inventoryItem == null)
                {
                    // Create shell if it was physically found but didn't exist in system
                    inventoryItem = new InventoryItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = itemDto.ProductId,
                        LocationId = request.LocationId
                    };
                    _context.InventoryItems.Add(inventoryItem);
                }

                var beforeQty = inventoryItem.AvailableQuantity;

                var ccItem = new CycleCountItem
                {
                    Id = Guid.NewGuid(),
                    CycleCountId = cycleCount.Id,
                    ProductId = itemDto.ProductId,
                    ExpectedQuantity = beforeQty,
                    PhysicalQuantity = itemDto.PhysicalQuantity
                };
                cycleCount.Items.Add(ccItem);

                var variance = ccItem.Variance;

                if (variance != 0)
                {
                    // Apply the variance
                    if (variance > 0)
                        inventoryItem.Add(variance);
                    else
                        inventoryItem.Deduct(Math.Abs(variance));

                    var ledger = new InventoryTransaction
                    {
                        Id = Guid.NewGuid(),
                        InventoryItemId = inventoryItem.Id,
                        ProductId = itemDto.ProductId,
                        LocationId = request.LocationId,
                        QuantityChange = variance,
                        BeforeQuantity = beforeQty,
                        AfterQuantity = inventoryItem.AvailableQuantity,
                        TransactionType = variance > 0 ? InventoryTransactionTypeEnum.ManualAdjustmentIncrease : InventoryTransactionTypeEnum.ManualAdjustmentDecrease,
                        SourceReferenceId = ccItem.Id.ToString(),
                        SourceSystem = "IMTP_CycleCount",
                        CorrelationId = cycleCount.Id.ToString(),
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "IMTP_System"
                    };

                    _context.InventoryTransactions.Add(ledger);
                }
            }

            _context.CycleCounts.Add(cycleCount);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return cycleCount.Id;
        }
    }
}
