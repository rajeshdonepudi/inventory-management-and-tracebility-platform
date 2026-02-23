using MediatR;

namespace IMTP.Application.Features.Inventory.Queries.GetInventory
{
    public class GetInventoryHistoryQuery
    : IRequest<List<InventoryTransactionDto>>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }

        public GetInventoryHistoryQuery(Guid productId, Guid locationId)
        {
            ProductId = productId;
            LocationId = locationId;
        }
    }

}
