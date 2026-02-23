using MediatR;
using Microsoft.EntityFrameworkCore;
using IMTP.Domain.Enums;
using Inventory.Domain.Entities;

namespace IMTP.Application.Features.PurchaseOrders.Commands
{
    public record ReceivePurchaseOrderCommand(Guid PurchaseOrderId, string ReceivedBy) : IRequest<bool>;

    public class ReceivePurchaseOrderCommandHandler : IRequestHandler<ReceivePurchaseOrderCommand, bool>
    {
        private readonly IMTPDbContext _context;

        public ReceivePurchaseOrderCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ReceivePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId, cancellationToken);

            if (po == null)
                throw new InvalidOperationException("Purchase Order not found.");

            if (po.Status == PurchaseOrderStatus.Received)
                throw new InvalidOperationException("This Purchase Order has already been received.");

            if (po.Status == PurchaseOrderStatus.Cancelled)
                throw new InvalidOperationException("Cannot receive a cancelled Purchase Order.");

            using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                foreach (var line in po.Lines)
                {
                    // Find or create the InventoryItem at the destination
                    var invItem = await _context.InventoryItems
                        .FirstOrDefaultAsync(i => i.ProductId == line.ProductId && i.LocationId == line.LocationId, cancellationToken);

                    int beforeQty;
                    if (invItem == null)
                    {
                        beforeQty = 0;
                        invItem = new InventoryItem
                        {
                            Id = Guid.NewGuid(),
                            ProductId = line.ProductId,
                            LocationId = line.LocationId
                        };
                        _context.InventoryItems.Add(invItem);
                    }
                    else
                    {
                        beforeQty = invItem.AvailableQuantity;
                    }

                    invItem.Add(line.OrderedQuantity);

                    var ledger = new InventoryTransaction
                    {
                        Id = Guid.NewGuid(),
                        InventoryItemId = invItem.Id,
                        ProductId = line.ProductId,
                        LocationId = line.LocationId,
                        TransactionType = InventoryTransactionTypeEnum.PurchaseOrderReceipt,
                        QuantityChange = line.OrderedQuantity,
                        BeforeQuantity = beforeQty,
                        AfterQuantity = invItem.AvailableQuantity,
                        Reason = $"PO Receipt | Unit Cost: {line.UnitCost:C}",
                        SourceReferenceId = po.Id.ToString(),
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = request.ReceivedBy
                    };
                    _context.InventoryTransactions.Add(ledger);

                    // Update received qty on the line
                    line.ReceivedQuantity = line.OrderedQuantity;
                }

                po.Status = PurchaseOrderStatus.Received;

                await _context.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);

                return true;
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
