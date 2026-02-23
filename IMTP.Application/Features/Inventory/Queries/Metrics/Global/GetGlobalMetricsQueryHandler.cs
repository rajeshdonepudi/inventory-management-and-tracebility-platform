using IMTP.Application.Features.Inventory.Queries.Metrics.Global;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries.Metrics.Global
{
    public class GetGlobalMetricsQueryHandler : IRequestHandler<GetGlobalMetricsQuery, GlobalMetricsDto>
    {
        private readonly IMTPDbContext _context;

        public GetGlobalMetricsQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<GlobalMetricsDto> Handle(GetGlobalMetricsQuery request, CancellationToken cancellationToken)
        {
            var totalProducts = await _context.Products.CountAsync(cancellationToken);
            var totalLocations = await _context.Locations.CountAsync(cancellationToken);
            
            var stockSummary = await _context.InventoryItems
                .AsNoTracking()
                .GroupBy(x => 1)
                .Select(g => new
                {
                    TotalUnits = g.Sum(x => x.AvailableQuantity),
                    LowStockCount = g.Count(x => x.AvailableQuantity <= 10)
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new GlobalMetricsDto
            {
                TotalProducts = totalProducts,
                TotalLocations = totalLocations,
                TotalStockUnits = stockSummary?.TotalUnits ?? 0,
                LowStockItems = stockSummary?.LowStockCount ?? 0
            };
        }
    }
}
