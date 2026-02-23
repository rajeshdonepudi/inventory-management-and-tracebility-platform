using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Products.Commands.BulkDeleteProducts
{
    public class BulkDeleteProductsCommandHandler : IRequestHandler<BulkDeleteProductsCommand, bool>
    {
        private readonly IMTPDbContext _context;

        public BulkDeleteProductsCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(BulkDeleteProductsCommand request, CancellationToken cancellationToken)
        {
            if (request.Ids == null || !request.Ids.Any())
            {
                return false;
            }

            var products = await _context.Products
                .Where(p => request.Ids.Contains(p.Id))
                .ToListAsync(cancellationToken);

            if (!products.Any())
            {
                return false;
            }

            foreach (var product in products)
            {
                var totalStock = await _context.InventoryItems
                    .Where(i => i.ProductId == product.Id)
                    .SumAsync(i => i.AvailableQuantity + i.ReservedQuantity, cancellationToken);

                if (totalStock > 0)
                {
                    throw new InvalidOperationException($"Cannot delete product '{product.Name}' because it currently has {totalStock} units in stock. Please reduce inventory to zero first.");
                }

                product.IsActive = false; // Soft delete
            }

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
