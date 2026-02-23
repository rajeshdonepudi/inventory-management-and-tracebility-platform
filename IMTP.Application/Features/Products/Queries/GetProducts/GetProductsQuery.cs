using MediatR;
using IMTP.Application.Features.Products.Queries;

namespace IMTP.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQuery : IRequest<List<ProductDto>> { }
}
