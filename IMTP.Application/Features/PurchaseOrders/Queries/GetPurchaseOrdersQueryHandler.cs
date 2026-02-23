using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.PurchaseOrders.Queries
{
    public class GetPurchaseOrdersQueryHandler : IRequestHandler<GetPurchaseOrdersQuery, List<PurchaseOrderDto>>
    {
        private readonly IMTPDbContext _context;

        public GetPurchaseOrdersQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<PurchaseOrderDto>> Handle(GetPurchaseOrdersQuery request, CancellationToken cancellationToken)
        {
            var pos = await _context.PurchaseOrders
                .AsNoTracking()
                .Include(po => po.Supplier)
                .Include(po => po.Lines)
                    .ThenInclude(l => l.Product)
                .Include(po => po.Lines)
                    .ThenInclude(l => l.Location)
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync(cancellationToken);

            return pos.Select(po => new PurchaseOrderDto
            {
                Id = po.Id,
                SupplierId = po.SupplierId,
                SupplierName = po.Supplier.Name,
                Status = po.Status.ToString(),
                ExpectedDeliveryDate = po.ExpectedDeliveryDate,
                Notes = po.Notes,
                CreatedAt = po.CreatedAt,
                CreatedBy = po.CreatedBy,
                Lines = po.Lines.Select(l => new PurchaseOrderLineDto
                {
                    Id = l.Id,
                    ProductId = l.ProductId,
                    ProductName = l.Product.Name,
                    Sku = l.Product.SKU,
                    LocationId = l.LocationId,
                    LocationName = l.Location.Name,
                    OrderedQuantity = l.OrderedQuantity,
                    ReceivedQuantity = l.ReceivedQuantity,
                    UnitCost = l.UnitCost,
                    Notes = l.Notes
                }).ToList()
            }).ToList();
        }
    }
}
