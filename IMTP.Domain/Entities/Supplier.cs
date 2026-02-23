using Inventory.Domain.Entities;

namespace IMTP.Domain.Entities
{
    public class Supplier
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public string? ContactEmail { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = default!;

        public ICollection<PurchaseOrder> PurchaseOrders { get; set; }
            = new List<PurchaseOrder>();
    }
}
