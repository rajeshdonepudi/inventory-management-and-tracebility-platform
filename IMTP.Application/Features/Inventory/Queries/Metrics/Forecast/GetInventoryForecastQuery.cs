using MediatR;

namespace IMTP.Application.Features.Inventory.Queries.Metrics.Forecast
{
    public class GetInventoryForecastQuery : IRequest<InventoryForecastDto>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }
        public int HistoryDays { get; }

        public GetInventoryForecastQuery(Guid productId, Guid locationId, int historyDays = 30)
        {
            ProductId = productId;
            LocationId = locationId;
            HistoryDays = historyDays;
        }
    }

    public class InventoryForecastDto
    {
        public int CurrentQuantity { get; set; }
        public double AverageDailyConsumption { get; set; }
        public int DaysOfSupply { get; set; }
        public DateTime? EstimatedStockoutDate { get; set; }
    }
}
