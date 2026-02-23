using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries.GetInventory
{
    public class GetInventoryHistoryQueryHandler
    : IRequestHandler<GetInventoryHistoryQuery, List<InventoryTransactionDto>>
    {
        private readonly IMTPDbContext _context;

        public GetInventoryHistoryQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryTransactionDto>> Handle(
            GetInventoryHistoryQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryTransactions
                .AsNoTracking()
                .Where(x =>
                    x.ProductId == request.ProductId &&
                    x.LocationId == request.LocationId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new InventoryTransactionDto
                {
                    QuantityChange = x.QuantityChange,
                    BeforeQuantity = x.BeforeQuantity,
                    AfterQuantity = x.AfterQuantity,
                    TransactionType = x.TransactionType.ToString(),
                    SourceSystem = x.SourceSystem,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }
    }

}
