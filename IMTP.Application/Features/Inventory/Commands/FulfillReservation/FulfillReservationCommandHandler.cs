using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Commands.FulfillReservation
{
    public class FulfillReservationCommandHandler
    : IRequestHandler<FulfillReservationCommand, int>
    {
        private readonly IMTPDbContext _context;

        public FulfillReservationCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(
            FulfillReservationCommand request,
            CancellationToken cancellationToken)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            // Idempotency check 
            var existing = await _context.InventoryTransactions
                .FirstOrDefaultAsync(x =>
                    x.SourceReferenceId == request.SourceReferenceId,
                    cancellationToken);

            if (existing != null)
            {
                await transaction.CommitAsync(cancellationToken);
                return existing.AfterQuantity;
            }

            var inventory = await _context.InventoryItems
                .FirstOrDefaultAsync(x =>
                    x.ProductId == request.ProductId &&
                    x.LocationId == request.LocationId,
                    cancellationToken);

            if (inventory == null)
                throw new Exception("Inventory not found.");

            // Concurrency Control
            if (request.RowVersion != null)
            {
                _context.Entry(inventory).Property(i => i.RowVersion).OriginalValue = request.RowVersion;
            }

            var beforeQty = inventory.AvailableQuantity;

            // Mutate domain - physically drops reserved stock out of the warehouse
            inventory.FulfillReservation(request.Quantity);

            // Create ledger entry
            var ledger = new InventoryTransaction
            {
                Id = Guid.NewGuid(),
                InventoryItemId = inventory.Id,
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                QuantityChange = -request.Quantity,
                BeforeQuantity = beforeQty,
                AfterQuantity = inventory.AvailableQuantity, // Note: AvailableQuantity does not change during Fulfillment, only Reserved drops.
                TransactionType = InventoryTransactionTypeEnum.OrderDeduction,
                SourceReferenceId = request.SourceReferenceId,
                SourceSystem = request.SourceSystem,
                CorrelationId = request.CorrelationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.SourceSystem
            };

            _context.InventoryTransactions.Add(ledger);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // Return latest available
            return inventory.AvailableQuantity;
        }
    }
}
