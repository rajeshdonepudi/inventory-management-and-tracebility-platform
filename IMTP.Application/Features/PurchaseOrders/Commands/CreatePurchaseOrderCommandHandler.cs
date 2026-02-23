using MediatR;
using IMTP.Domain.Enums;
using Inventory.Domain.Entities;

namespace IMTP.Application.Features.PurchaseOrders.Commands
{
    public class CreatePurchaseOrderCommandHandler : IRequestHandler<CreatePurchaseOrderCommand, Guid>
    {
        private readonly IMTPDbContext _context;

        public CreatePurchaseOrderCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            if (!request.Lines.Any())
                throw new ArgumentException("A purchase order must have at least one line item.");

            var po = new PurchaseOrder
            {
                Id = Guid.NewGuid(),
                SupplierId = request.SupplierId,
                Status = PurchaseOrderStatus.Draft,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            foreach (var line in request.Lines)
            {
                po.Lines.Add(new PurchaseOrderLine
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = po.Id,
                    ProductId = line.ProductId,
                    LocationId = line.LocationId,
                    OrderedQuantity = line.OrderedQuantity,
                    ReceivedQuantity = 0,
                    UnitCost = line.UnitCost,
                    Notes = line.Notes
                });
            }

            _context.PurchaseOrders.Add(po);
            await _context.SaveChangesAsync(cancellationToken);

            return po.Id;
        }
    }
}
