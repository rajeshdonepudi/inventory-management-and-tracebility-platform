using IMTP.Application.Features.Products.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        private readonly IMTPDbContext _context;

        public GetProductsQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Barcode = p.Barcode,
                    IsActive = p.IsActive
                })
                .ToListAsync(cancellationToken);
        }
    }
}
