using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IMTP.Api.BackgroundServices
{
    public class LowStockAlertWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<LowStockAlertWorker> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromHours(12);

        public LowStockAlertWorker(IServiceProvider serviceProvider, ILogger<LowStockAlertWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Low Stock Alert Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckForLowStockAnomalies(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing Low Stock Alert Worker.");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("Low Stock Alert Background Service is stopping.");
        }

        private async Task CheckForLowStockAnomalies(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IMTPDbContext>();

            // Hardcode threshold for now. In reality, could be dynamic per product.
            var lowStockThreshold = 10; 

            var vulnerableItems = await context.InventoryItems
                .Where(i => i.AvailableQuantity < lowStockThreshold)
                .ToListAsync(stoppingToken);

            foreach (var item in vulnerableItems)
            {
                // Verify we haven't already alerted for this specific item recently (e.g., in the past 24 hours)
                var recentAlert = await context.SystemAlerts
                    .AnyAsync(a => a.ProductId == item.ProductId 
                                && a.LocationId == item.LocationId 
                                && a.AlertType == "LowStock"
                                && a.CreatedAt >= DateTime.UtcNow.AddHours(-24)
                                && !a.IsResolved, stoppingToken);

                if (!recentAlert)
                {
                    // Trigger new alert
                    var alert = new SystemAlert
                    {
                        Id = Guid.NewGuid(),
                        AlertType = "LowStock",
                        Message = $"Critical Low Stock: Product ID {item.ProductId} at Location {item.LocationId} has dropped to {item.AvailableQuantity} units.",
                        ProductId = item.ProductId,
                        LocationId = item.LocationId,
                        IsResolved = false,
                        CreatedAt = DateTime.UtcNow
                    };
                    
                    context.SystemAlerts.Add(alert);
                    _logger.LogWarning(alert.Message);
                }
            }

            await context.SaveChangesAsync(stoppingToken);
        }
    }
}
