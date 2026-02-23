using IMTP.Application.Features.Products.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Products.Queries.GetProductByBarcode
{
    public class GetProductByBarcodeQueryHandler : IRequestHandler<GetProductByBarcodeQuery, ProductDto?>
    {
        private readonly IMTPDbContext _context;

        public GetProductByBarcodeQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDto?> Handle(GetProductByBarcodeQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Barcode)) return null;

            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive && p.Barcode == request.Barcode)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Barcode = p.Barcode,
                    IsActive = p.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken);

            return product;
        }
    }
}
