using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Returns.Commands.ProcessReturn
{
    public class ProcessReturnCommandHandler : IRequestHandler<ProcessReturnCommand, Guid>
    {
        private readonly IMTPDbContext _context;

        public ProcessReturnCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(ProcessReturnCommand request, CancellationToken cancellationToken)
        {
            var existing = await _context.ReturnAuthorizations
                .FirstOrDefaultAsync(r => r.RmaNumber == request.RmaNumber, cancellationToken);
            
            if (existing != null) return existing.Id;

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var returnAuth = new ReturnAuthorization
            {
                Id = Guid.NewGuid(),
                RmaNumber = request.RmaNumber,
                OriginalSalesOrderId = request.OriginalSalesOrderId,
                Status = ReturnStatusEnum.Received,
                Reason = request.Reason,
                CreatedAt = DateTime.UtcNow,
                ProcessedAt = DateTime.UtcNow
            };

            foreach (var itemDto in request.Items)
            {
                var returnItem = new ReturnItem
                {
                    Id = Guid.NewGuid(),
                    ReturnAuthorizationId = returnAuth.Id,
                    ProductId = itemDto.ProductId,
                    DestinationLocationId = itemDto.DestinationLocationId,
                    QuantityReceived = itemDto.QuantityReceived,
                    Condition = itemDto.Condition
                };
                returnAuth.Items.Add(returnItem);

                // Add Stock back to the specific Destination Location directly
                var inventoryItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == itemDto.ProductId && i.LocationId == itemDto.DestinationLocationId, cancellationToken);

                if (inventoryItem == null)
                {
                    // Create minimal shell if product wasn't stocked here before
                    inventoryItem = new InventoryItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = itemDto.ProductId,
                        LocationId = itemDto.DestinationLocationId
                    };
                    _context.InventoryItems.Add(inventoryItem);
                }

                var beforeQty = inventoryItem.AvailableQuantity;
                inventoryItem.Add(itemDto.QuantityReceived); // Instantly increases available bounds

                var ledger = new InventoryTransaction
                {
                    Id = Guid.NewGuid(),
                    InventoryItemId = inventoryItem.Id,
                    ProductId = itemDto.ProductId,
                    LocationId = itemDto.DestinationLocationId,
                    QuantityChange = itemDto.QuantityReceived,
                    BeforeQuantity = beforeQty,
                    AfterQuantity = inventoryItem.AvailableQuantity,
                    TransactionType = InventoryTransactionTypeEnum.ReturnAddition,
                    SourceReferenceId = returnItem.Id.ToString(), 
                    SourceSystem = "IMTP_Returns",
                    CorrelationId = returnAuth.Id.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "IMTP_System"
                };

                _context.InventoryTransactions.Add(ledger);
            }

            _context.ReturnAuthorizations.Add(returnAuth);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return returnAuth.Id;
        }
    }
}
