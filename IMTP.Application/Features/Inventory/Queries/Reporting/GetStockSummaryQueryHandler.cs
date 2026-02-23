using IMTP.Contracts.Responses;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace IMTP.Application.Features.Inventory.Queries.Reporting
{
    public class GetStockSummaryQueryHandler
    : IRequestHandler<GetStockSummaryQuery, StockSummaryDto>
    {
        private readonly IMTPDbContext _context;

        public GetStockSummaryQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<StockSummaryDto> Handle(
            GetStockSummaryQuery request,
            CancellationToken cancellationToken)
        {
            var transactions = await _context.InventoryTransactions
                .AsNoTracking()
                .Where(x =>
                    x.ProductId == request.ProductId &&
                    x.LocationId == request.LocationId &&
                    x.CreatedAt >= request.From &&
                    x.CreatedAt <= request.To)
                .ToListAsync(cancellationToken);

            return new StockSummaryDto
            {
                TotalInflow = transactions
                    .Where(x => x.QuantityChange > 0)
                    .Sum(x => x.QuantityChange),

                TotalOutflow = transactions
                    .Where(x => x.QuantityChange < 0)
                    .Sum(x => Math.Abs(x.QuantityChange))
            };
        }
    }

}
