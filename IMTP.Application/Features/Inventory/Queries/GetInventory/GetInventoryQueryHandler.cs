using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Queries.GetInventory
{
    public class GetInventoryQueryHandler
        : IRequestHandler<GetInventoryQuery, InventoryDto>
    {
        private readonly IMTPDbContext _context;

        public GetInventoryQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryDto> Handle(
            GetInventoryQuery request,
            CancellationToken cancellationToken)
        {
            var inventory = await _context.InventoryItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ProductId == request.ProductId &&
                    x.LocationId == request.LocationId,
                    cancellationToken);

            if (inventory == null)
                throw new Exception("Inventory not found.");

            return new InventoryDto
            {
                AvailableQuantity = inventory.AvailableQuantity,
                ReservedQuantity = inventory.ReservedQuantity
            };
        }
    }

}
