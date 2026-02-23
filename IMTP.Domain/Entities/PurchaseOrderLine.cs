namespace Inventory.Domain.Entities
{
    public class PurchaseOrderLine
    {
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; } = default!;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public Guid LocationId { get; set; }
        public Location Location { get; set; } = default!;

        public int OrderedQuantity { get; set; }
        public int ReceivedQuantity { get; set; } = 0;
        public decimal UnitCost { get; set; }

        public string? Notes { get; set; }
    }
}
