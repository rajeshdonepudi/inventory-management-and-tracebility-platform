using MediatR;
using Microsoft.EntityFrameworkCore;
using IMTP.Domain.Enums;
using Inventory.Domain.Entities;

namespace IMTP.Application.Features.Inventory.Commands.TransferStock
{
    public class TransferStockCommandHandler : IRequestHandler<TransferStockCommand, TransferStockResponse>
    {
        private readonly IMTPDbContext _context;

        public TransferStockCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<TransferStockResponse> Handle(TransferStockCommand request, CancellationToken cancellationToken)
        {
            if (request.Quantity <= 0)
                throw new ArgumentException("Transfer quantity must be greater than zero.");

            if (request.SourceLocationId == request.DestinationLocationId)
                throw new ArgumentException("Cannot transfer stock to the same location.");

            using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // 1. DEDUCT FROM SOURCE
                var sourceItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.LocationId == request.SourceLocationId, cancellationToken);

                if (sourceItem == null)
                    throw new InvalidOperationException("Source inventory record not found for this product and location.");

                int sourceBefore = sourceItem.AvailableQuantity;

                // Deduct() throws InvalidOperationException("Insufficient stock.") if quantity > available
                sourceItem.Deduct(request.Quantity);

                var sourceLedger = new InventoryTransaction
                {
                    Id = Guid.NewGuid(),
                    InventoryItemId = sourceItem.Id,
                    ProductId = sourceItem.ProductId,
                    LocationId = sourceItem.LocationId,
                    TransactionType = InventoryTransactionTypeEnum.TransferOut,
                    QuantityChange = -request.Quantity,
                    BeforeQuantity = sourceBefore,
                    AfterQuantity = sourceItem.AvailableQuantity,
                    Reason = request.Reason ?? $"Transfer to location {request.DestinationLocationId}",
                    SourceReferenceId = request.DestinationLocationId.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = request.CurrentUserId
                };
                _context.InventoryTransactions.Add(sourceLedger);

                // 2. ADD TO DESTINATION
                var destItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.LocationId == request.DestinationLocationId, cancellationToken);

                int destBefore;
                if (destItem == null)
                {
                    // Validate destination location exists
                    var locationExists = await _context.Locations.AnyAsync(l => l.Id == request.DestinationLocationId, cancellationToken);
                    if (!locationExists)
                        throw new InvalidOperationException($"Destination location not found.");

                    destBefore = 0;
                    destItem = new InventoryItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = request.ProductId,
                        LocationId = request.DestinationLocationId
                    };
                    _context.InventoryItems.Add(destItem);
                }
                else
                {
                    destBefore = destItem.AvailableQuantity;
                }

                destItem.Add(request.Quantity);

                var destLedger = new InventoryTransaction
                {
                    Id = Guid.NewGuid(),
                    InventoryItemId = destItem.Id,
                    ProductId = destItem.ProductId,
                    LocationId = destItem.LocationId,
                    TransactionType = InventoryTransactionTypeEnum.TransferIn,
                    QuantityChange = request.Quantity,
                    BeforeQuantity = destBefore,
                    AfterQuantity = destItem.AvailableQuantity,
                    Reason = request.Reason ?? $"Transfer from location {request.SourceLocationId}",
                    SourceReferenceId = request.SourceLocationId.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = request.CurrentUserId
                };
                _context.InventoryTransactions.Add(destLedger);

                await _context.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);

                return new TransferStockResponse
                {
                    Success = true,
                    Message = "Stock transferred successfully.",
                    SourceTransactionId = sourceLedger.Id,
                    DestinationTransactionId = destLedger.Id
                };
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync(cancellationToken);
                throw new InvalidOperationException("A concurrency conflict was detected. Another user modified the inventory during your transfer. Please try again.");
            }
            catch (Exception)
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
