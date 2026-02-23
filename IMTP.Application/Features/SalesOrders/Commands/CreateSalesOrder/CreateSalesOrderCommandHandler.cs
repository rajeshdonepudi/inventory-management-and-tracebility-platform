using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.SalesOrders.Commands.CreateSalesOrder
{
    public class CreateSalesOrderCommandHandler : IRequestHandler<CreateSalesOrderCommand, Guid>
    {
        private readonly IMTPDbContext _context;

        public CreateSalesOrderCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateSalesOrderCommand request, CancellationToken cancellationToken)
        {
            // Idempotency check 
            var existing = await _context.SalesOrders
                .FirstOrDefaultAsync(o => o.ExternalOrderId == request.ExternalOrderId, cancellationToken);
            
            if (existing != null) return existing.Id;

            // Start DB Transaction for atomicity across the entire order
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var salesOrder = new SalesOrder
            {
                Id = Guid.NewGuid(),
                ExternalOrderId = request.ExternalOrderId,
                CustomerId = request.CustomerId,
                Status = SalesOrderStatusEnum.Reserved, // We try to reserve stock immediately
                CreatedAt = DateTime.UtcNow,
                ReservedAt = DateTime.UtcNow
            };

            foreach (var item in request.Items)
            {
                var orderItem = new SalesOrderItem
                {
                    Id = Guid.NewGuid(),
                    SalesOrderId = salesOrder.Id,
                    ProductId = item.ProductId,
                    LocationId = item.LocationId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                salesOrder.Items.Add(orderItem);

                // Reserve Inventory
                var inventoryItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == item.ProductId && i.LocationId == item.LocationId, cancellationToken);

                if (inventoryItem == null)
                    throw new Exception($"Inventory not found for Product {item.ProductId} at Location {item.LocationId}.");

                var beforeQty = inventoryItem.AvailableQuantity;
                inventoryItem.Reserve(item.Quantity);

                var ledger = new InventoryTransaction
                {
                    Id = Guid.NewGuid(),
                    InventoryItemId = inventoryItem.Id,
                    ProductId = item.ProductId,
                    LocationId = item.LocationId,
                    QuantityChange = -item.Quantity,
                    BeforeQuantity = beforeQty,
                    AfterQuantity = inventoryItem.AvailableQuantity,
                    TransactionType = InventoryTransactionTypeEnum.Reservation,
                    SourceReferenceId = orderItem.Id.ToString(), // Link to the order line
                    SourceSystem = "IMTP_SalesOrder",
                    CorrelationId = salesOrder.Id.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "IMTP_System"
                };

                _context.InventoryTransactions.Add(ledger);
            }

            _context.SalesOrders.Add(salesOrder);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return salesOrder.Id;
        }
    }
}
