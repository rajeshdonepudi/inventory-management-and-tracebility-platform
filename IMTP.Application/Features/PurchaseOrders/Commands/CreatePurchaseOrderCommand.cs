using MediatR;

namespace IMTP.Application.Features.PurchaseOrders.Commands
{
    public class PurchaseOrderLineInput
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public int OrderedQuantity { get; set; }
        public decimal UnitCost { get; set; }
        public string? Notes { get; set; }
    }

    public class CreatePurchaseOrderCommand : IRequest<Guid>
    {
        public Guid SupplierId { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string? Notes { get; set; }
        public List<PurchaseOrderLineInput> Lines { get; set; } = new();
        public string CreatedBy { get; set; } = default!;
    }
}
