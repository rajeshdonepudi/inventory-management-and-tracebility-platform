using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Suppliers.Queries
{
    public class GetSuppliersQueryHandler : IRequestHandler<GetSuppliersQuery, List<SupplierDto>>
    {
        private readonly IMTPDbContext _context;

        public GetSuppliersQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<SupplierDto>> Handle(GetSuppliersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .Select(s => new SupplierDto(s.Id, s.Name, s.ContactEmail, s.Phone, s.Address, s.IsActive, s.CreatedAt))
                .ToListAsync(cancellationToken);
        }
    }
}
