using IMTP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries.Metrics.Forecast
{
    public class GetInventoryForecastQueryHandler : IRequestHandler<GetInventoryForecastQuery, InventoryForecastDto>
    {
        private readonly IMTPDbContext _context;

        public GetInventoryForecastQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryForecastDto> Handle(GetInventoryForecastQuery request, CancellationToken cancellationToken)
        {
            var inventory = await _context.InventoryItems
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.LocationId == request.LocationId, cancellationToken);
            
            if (inventory == null)
                return new InventoryForecastDto { CurrentQuantity = 0, AverageDailyConsumption = 0, DaysOfSupply = 0 };

            var cutoffDate = DateTime.UtcNow.AddDays(-request.HistoryDays);

            // Sum all outward movement (Order Fulfillment and Deductions) over the past window
            var totalDeducted = await _context.InventoryTransactions
                .AsNoTracking()
                .Where(t => t.ProductId == request.ProductId &&
                            t.LocationId == request.LocationId &&
                            (t.TransactionType == InventoryTransactionTypeEnum.OrderDeduction || 
                             t.TransactionType == InventoryTransactionTypeEnum.ManualAdjustmentDecrease) &&
                            t.CreatedAt >= cutoffDate)
                .SumAsync(t => Math.Abs(t.QuantityChange), cancellationToken);

            var avgDaily = (double)totalDeducted / request.HistoryDays;

            int daysOfSupply = avgDaily > 0 
                ? (int)Math.Floor(inventory.AvailableQuantity / avgDaily) 
                : 999; // Represents practically infinite / no consumption

            DateTime? estimatedOut = avgDaily > 0 
                ? DateTime.UtcNow.AddDays(daysOfSupply) 
                : null;

            return new InventoryForecastDto
            {
                CurrentQuantity = inventory.AvailableQuantity,
                AverageDailyConsumption = Math.Round(avgDaily, 2),
                DaysOfSupply = daysOfSupply,
                EstimatedStockoutDate = estimatedOut
            };
        }
    }
}
