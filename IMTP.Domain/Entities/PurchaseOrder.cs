using IMTP.Domain.Enums;

namespace Inventory.Domain.Entities
{
    public class PurchaseOrder
    {
        public Guid Id { get; set; }

        public Guid SupplierId { get; set; }
        public IMTP.Domain.Entities.Supplier Supplier { get; set; } = default!;

        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;

        public DateTime? ExpectedDeliveryDate { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = default!;

        public ICollection<PurchaseOrderLine> Lines { get; set; }
            = new List<PurchaseOrderLine>();
    }
}
