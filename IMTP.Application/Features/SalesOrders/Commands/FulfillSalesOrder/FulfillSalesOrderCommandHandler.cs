using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.SalesOrders.Commands.FulfillSalesOrder
{
    public class FulfillSalesOrderCommandHandler : IRequestHandler<FulfillSalesOrderCommand, bool>
    {
        private readonly IMTPDbContext _context;

        public FulfillSalesOrderCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(FulfillSalesOrderCommand request, CancellationToken cancellationToken)
        {
            var salesOrder = await _context.SalesOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == request.SalesOrderId, cancellationToken);
            
            if (salesOrder == null) throw new Exception("Sales Order not found.");
            if (salesOrder.Status == SalesOrderStatusEnum.Fulfilled) return true; // Idempotent

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            salesOrder.Status = SalesOrderStatusEnum.Fulfilled;
            salesOrder.FulfilledAt = DateTime.UtcNow;

            foreach (var item in salesOrder.Items)
            {
                var inventoryItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == item.ProductId && i.LocationId == item.LocationId, cancellationToken);

                if (inventoryItem == null)
                    throw new Exception($"Inventory not found for Product {item.ProductId} at Location {item.LocationId}.");

                var beforeQty = inventoryItem.AvailableQuantity;
                
                // Physically deducts previously reserved stock 
                inventoryItem.FulfillReservation(item.Quantity);

                var ledger = new InventoryTransaction
                {
                    Id = Guid.NewGuid(),
                    InventoryItemId = inventoryItem.Id,
                    ProductId = item.ProductId,
                    LocationId = item.LocationId,
                    QuantityChange = -item.Quantity,
                    BeforeQuantity = beforeQty,
                    AfterQuantity = inventoryItem.AvailableQuantity, // Since it deduction is from Reserved, Available shouldn't change here
                    TransactionType = InventoryTransactionTypeEnum.OrderDeduction,
                    SourceReferenceId = item.Id.ToString() + "_FULFILL", // Unique ref
                    SourceSystem = "IMTP_SalesOrder",
                    CorrelationId = salesOrder.Id.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "IMTP_System"
                };

                _context.InventoryTransactions.Add(ledger);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return true;
        }
    }
}
