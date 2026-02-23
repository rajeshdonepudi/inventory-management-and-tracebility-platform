using IMTP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries.GetHistoricalInventory
{
    public class GetHistoricalInventoryQueryHandler : IRequestHandler<GetHistoricalInventoryQuery, HistoricalInventoryResult>
    {
        private readonly IMTPDbContext _context;

        public GetHistoricalInventoryQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<HistoricalInventoryResult> Handle(GetHistoricalInventoryQuery request, CancellationToken cancellationToken)
        {
            // O(1) Time-Travel Logic: 
            // The exact Available Quantity at `request.Date` is precisely the BeforeQuantity
            // of the *very first* transaction that occurred AFTER `request.Date`.
            var earliestTxAfterDate = await _context.InventoryTransactions
                .Where(t => t.ProductId == request.ProductId && t.LocationId == request.LocationId && t.CreatedAt > request.Date)
                .OrderBy(t => t.CreatedAt) // Oldest first
                .FirstOrDefaultAsync(cancellationToken);

            int historicalAvailableQuantity;

            if (earliestTxAfterDate != null)
            {
                // The stock was exactly this right before the transaction mutated it
                historicalAvailableQuantity = earliestTxAfterDate.BeforeQuantity;
            }
            else
            {
                // No transactions occurred after the requested date, so the Historical balance IS the Current balance.
                var currentItem = await _context.InventoryItems
                    .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.LocationId == request.LocationId, cancellationToken);
                
                historicalAvailableQuantity = currentItem?.AvailableQuantity ?? 0;
            }

            // Calculate historical flows prior to the requested date
            var allPriorTxs = await _context.InventoryTransactions
                .Where(t => t.ProductId == request.ProductId && t.LocationId == request.LocationId && t.CreatedAt <= request.Date)
                .ToListAsync(cancellationToken);

            int totalInflow = allPriorTxs.Where(t => t.QuantityChange > 0).Sum(t => t.QuantityChange);
            int totalOutflow = Math.Abs(allPriorTxs.Where(t => t.QuantityChange < 0).Sum(t => t.QuantityChange));

            return new HistoricalInventoryResult
            {
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                RequestedDate = request.Date,
                HistoricalAvailableQuantity = historicalAvailableQuantity,
                TotalNetInflowPriorToDate = totalInflow,
                TotalNetOutflowPriorToDate = totalOutflow
            };
        }
    }
}
