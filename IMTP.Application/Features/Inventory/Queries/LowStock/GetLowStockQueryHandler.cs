using IMTP.Application.Features.Inventory.Queries.LowStock;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries.LowStock
{
    public class GetLowStockQueryHandler : IRequestHandler<GetLowStockQuery, List<LowStockAlertDto>>
    {
        private readonly IMTPDbContext _context;

        public GetLowStockQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<LowStockAlertDto>> Handle(
            GetLowStockQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryItems
                .AsNoTracking()
                .Where(i => i.AvailableQuantity <= request.Threshold)
                .Join(_context.Products,
                    i => i.ProductId,
                    p => p.Id,
                    (i, p) => new { Item = i, Product = p })
                .Join(_context.Locations,
                    x => x.Item.LocationId,
                    l => l.Id,
                    (x, l) => new LowStockAlertDto
                    {
                        ProductId = x.Item.ProductId,
                        ProductName = x.Product.Name,
                        SKU = x.Product.SKU,
                        LocationId = x.Item.LocationId,
                        LocationName = l.Name,
                        LocationCode = l.Code,
                        AvailableQuantity = x.Item.AvailableQuantity,
                        Threshold = request.Threshold
                    })
                .OrderBy(d => d.AvailableQuantity)
                .ToListAsync(cancellationToken);
        }
    }
}
