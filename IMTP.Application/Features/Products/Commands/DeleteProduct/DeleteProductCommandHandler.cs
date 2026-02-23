using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IMTPDbContext _context;

        public DeleteProductCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
                
            if (product == null)
            {
                return false;
            }

            var totalStock = await _context.InventoryItems
                .Where(i => i.ProductId == request.Id)
                .SumAsync(i => i.AvailableQuantity + i.ReservedQuantity, cancellationToken);

            if (totalStock > 0)
            {
                throw new InvalidOperationException($"Cannot delete product '{product.Name}' because it currently has {totalStock} units in stock.");
            }

            product.IsActive = false; // Soft delete
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
