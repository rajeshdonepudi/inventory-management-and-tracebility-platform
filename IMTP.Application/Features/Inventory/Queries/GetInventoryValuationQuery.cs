using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries
{
    // ── DTOs ─────────────────────────────────────────────────────────────────
    public class InventoryValuationLineDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public string Sku { get; set; } = default!;
        public Guid LocationId { get; set; }
        public string LocationName { get; set; } = default!;
        public int AvailableQuantity { get; set; }
        /// <summary>Weighted average unit cost from received PO lines.</summary>
        public decimal AverageUnitCost { get; set; }
        /// <summary>AvailableQuantity × AverageUnitCost</summary>
        public decimal TotalValue { get; set; }
    }

    public class InventoryValuationDto
    {
        public decimal GrandTotalValue { get; set; }
        public int TotalSkus { get; set; }
        public int TotalUnits { get; set; }
        public List<InventoryValuationLineDto> Lines { get; set; } = new();
    }

    // ── Query ────────────────────────────────────────────────────────────────
    public record GetInventoryValuationQuery() : IRequest<InventoryValuationDto>;

    // ── Handler ─────────────────────────────────────────────────────────────
    public class GetInventoryValuationQueryHandler
        : IRequestHandler<GetInventoryValuationQuery, InventoryValuationDto>
    {
        private readonly IMTPDbContext _context;

        public GetInventoryValuationQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryValuationDto> Handle(
            GetInventoryValuationQuery request,
            CancellationToken cancellationToken)
        {
            // 1. Load all inventory items that have stock
            var items = await _context.InventoryItems
                .AsNoTracking()
                .Include(i => i.Transactions)
                .Where(i => i.AvailableQuantity > 0)
                .Join(_context.Products,
                      i => i.ProductId,
                      p => p.Id,
                      (i, p) => new { Item = i, Product = p })
                .Join(_context.Locations,
                      x => x.Item.LocationId,
                      l => l.Id,
                      (x, loc) => new { x.Item, x.Product, Location = loc })
                .ToListAsync(cancellationToken);

            // 2. Load received PO lines to compute weighted avg cost per product
            //    Group by ProductId so we can look up cost for any product
            var poLines = await _context.PurchaseOrderLines
                .AsNoTracking()
                .Include(l => l.PurchaseOrder)
                .Where(l => l.PurchaseOrder.Status == IMTP.Domain.Enums.PurchaseOrderStatus.Received
                         && l.ReceivedQuantity > 0)
                .ToListAsync(cancellationToken);

            // Build a weighted average cost lookup keyed by ProductId
            var avgCostByProduct = poLines
                .GroupBy(l => l.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var totalCost = g.Sum(l => l.UnitCost * l.ReceivedQuantity);
                        var totalQty  = g.Sum(l => (decimal)l.ReceivedQuantity);
                        return totalQty > 0 ? totalCost / totalQty : 0m;
                    });

            // 3. Build valuation lines
            var lines = items.Select(x =>
            {
                var avgCost = avgCostByProduct.TryGetValue(x.Item.ProductId, out var c) ? c : 0m;
                var totalVal = avgCost * x.Item.AvailableQuantity;
                return new InventoryValuationLineDto
                {
                    ProductId        = x.Item.ProductId,
                    ProductName      = x.Product.Name,
                    Sku              = x.Product.SKU,
                    LocationId       = x.Item.LocationId,
                    LocationName     = x.Location.Name,
                    AvailableQuantity = x.Item.AvailableQuantity,
                    AverageUnitCost  = avgCost,
                    TotalValue       = totalVal
                };
            })
            .OrderByDescending(l => l.TotalValue)
            .ToList();

            return new InventoryValuationDto
            {
                GrandTotalValue = lines.Sum(l => l.TotalValue),
                TotalSkus       = lines.Select(l => l.ProductId).Distinct().Count(),
                TotalUnits      = lines.Sum(l => l.AvailableQuantity),
                Lines           = lines
            };
        }
    }
}
