using IMTP.Contracts.Responses;
using MediatR;
namespace IMTP.Application.Features.Inventory.Queries.Reporting
{
    using Microsoft.EntityFrameworkCore;

    public class GetStockMovementReportQueryHandler
        : IRequestHandler<GetStockMovementReportQuery, List<StockMovementReportDto>>
    {
        private readonly IMTPDbContext _context;

        public GetStockMovementReportQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<StockMovementReportDto>> Handle(
            GetStockMovementReportQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryTransactions
                .AsNoTracking()
                .Where(x =>
                    x.ProductId == request.ProductId &&
                    x.LocationId == request.LocationId &&
                    x.CreatedAt >= request.From &&
                    x.CreatedAt <= request.To)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new StockMovementReportDto
                {
                    Date = x.CreatedAt,
                    QuantityChange = x.QuantityChange,
                    TransactionType = x.TransactionType.ToString(),
                    SourceSystem = x.SourceSystem
                })
                .ToListAsync(cancellationToken);
        }
    }

}
