using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Categories.Queries
{
    public record CategoryDto(Guid Id, string Name, string? Description, string? ColorHex, int ProductCount);
    public record GetCategoriesQuery() : IRequest<List<CategoryDto>>;

    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
    {
        private readonly IMTPDbContext _context;
        public GetCategoriesQueryHandler(IMTPDbContext context) => _context = context;

        public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto(
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ColorHex,
                    c.Products.Count(p => p.IsActive)))
                .ToListAsync(cancellationToken);
        }
    }
}
