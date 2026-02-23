using MediatR;
using IMTP.Application.Features.Products.Queries;

namespace IMTP.Application.Features.Products.Queries.GetLocations
{
    public class GetLocationsQuery : IRequest<List<LocationDto>> { }
}
