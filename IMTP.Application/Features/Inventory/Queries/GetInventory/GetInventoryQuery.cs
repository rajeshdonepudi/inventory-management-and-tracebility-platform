using MediatR;

namespace IMTP.Application.Features.Inventory.Queries.GetInventory
{
    public class InventoryTransactionDto
    {
        public int QuantityChange { get; set; }
        public int BeforeQuantity { get; set; }
        public int AfterQuantity { get; set; }
        public string TransactionType { get; set; } = default!;
        public string SourceSystem { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }

    public class InventoryDto
    {
        public int AvailableQuantity { get; set; }
        public int ReservedQuantity { get; set; }
    }

    public class GetInventoryQuery : IRequest<InventoryDto>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }

        public GetInventoryQuery(Guid productId, Guid locationId)
        {
            ProductId = productId;
            LocationId = locationId;
        }
    }

}
