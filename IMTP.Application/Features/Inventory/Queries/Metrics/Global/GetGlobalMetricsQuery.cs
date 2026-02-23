using MediatR;

namespace IMTP.Application.Features.Inventory.Queries.Metrics.Global
{
    public class GetGlobalMetricsQuery : IRequest<GlobalMetricsDto>
    {
    }

    public class GlobalMetricsDto
    {
        public int TotalProducts { get; set; }
        public int TotalLocations { get; set; }
        public int TotalStockUnits { get; set; }
        public int LowStockItems { get; set; }
    }
}
