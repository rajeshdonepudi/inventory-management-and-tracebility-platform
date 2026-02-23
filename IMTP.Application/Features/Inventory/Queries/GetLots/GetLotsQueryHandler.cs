using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;

public class GetLotsQueryHandler : IRequestHandler<GetLotsQuery, List<InventoryLot>>
{
    private readonly IMTPDbContext _context;

    public GetLotsQueryHandler(IMTPDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryLot>> Handle(GetLotsQuery request, CancellationToken cancellationToken)
    {
        return await _context.InventoryLots
            .Include(l => l.InventoryItem)
            .Where(l => l.InventoryItem.ProductId == request.ProductId 
                     && l.InventoryItem.LocationId == request.LocationId
                     && l.Quantity > 0)
            .OrderBy(l => l.ExpiryDate ?? DateTime.MaxValue)
            .ToListAsync(cancellationToken);
    }
}
