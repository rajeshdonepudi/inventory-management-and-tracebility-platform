using MediatR;

namespace IMTP.Application.Features.Products.Commands.BulkDeleteProducts
{
    public class BulkDeleteProductsCommand : IRequest<bool>
    {
        public List<Guid> Ids { get; }

        public BulkDeleteProductsCommand(List<Guid> ids)
        {
            Ids = ids;
        }
    }
}
