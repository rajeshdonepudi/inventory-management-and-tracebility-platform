using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Commands.ReleaseReservation
{
    public class ReleaseReservationCommandHandler
    : IRequestHandler<ReleaseReservationCommand, int>
    {
        private readonly IMTPDbContext _context;

        public ReleaseReservationCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(
            ReleaseReservationCommand request,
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

            if (request.RowVersion != null)
            {
                _context.Entry(inventory).Property(i => i.RowVersion).OriginalValue = request.RowVersion;
            }

            var beforeQty = inventory.AvailableQuantity;

            inventory.ReleaseReservation(request.Quantity);

            var ledger = new InventoryTransaction
            {
                Id = Guid.NewGuid(),
                InventoryItemId = inventory.Id,
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                QuantityChange = request.Quantity,
                BeforeQuantity = beforeQty,
                AfterQuantity = inventory.AvailableQuantity,
                TransactionType = InventoryTransactionTypeEnum.ReservationRelease,
                SourceReferenceId = request.SourceReferenceId,
                SourceSystem = request.SourceSystem,
                CorrelationId = request.CorrelationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.SourceSystem
            };

            _context.InventoryTransactions.Add(ledger);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return inventory.AvailableQuantity;
        }
    }
}
