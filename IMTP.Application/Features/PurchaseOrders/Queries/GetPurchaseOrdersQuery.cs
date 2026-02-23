using MediatR;

namespace IMTP.Application.Features.PurchaseOrders.Queries
{
    public class PurchaseOrderLineDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public string Sku { get; set; } = default!;
        public Guid LocationId { get; set; }
        public string LocationName { get; set; } = default!;
        public int OrderedQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public decimal UnitCost { get; set; }
        public string? Notes { get; set; }
    }

    public class PurchaseOrderDto
    {
        public Guid Id { get; set; }
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = default!;
        public List<PurchaseOrderLineDto> Lines { get; set; } = new();
    }

    public record GetPurchaseOrdersQuery() : IRequest<List<PurchaseOrderDto>>;
}
