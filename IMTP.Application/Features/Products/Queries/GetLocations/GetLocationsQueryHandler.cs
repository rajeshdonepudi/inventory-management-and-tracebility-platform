using IMTP.Application.Features.Products.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Products.Queries.GetLocations
{
    public class GetLocationsQueryHandler : IRequestHandler<GetLocationsQuery, List<LocationDto>>
    {
        private readonly IMTPDbContext _context;

        public GetLocationsQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<List<LocationDto>> Handle(GetLocationsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Locations
                .AsNoTracking()
                .OrderBy(l => l.Name)
                .Select(l => new LocationDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Code = l.Code
                })
                .ToListAsync(cancellationToken);
        }
    }
}
