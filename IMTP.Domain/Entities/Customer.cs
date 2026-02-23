using System;

namespace IMTP.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; set; }
        
        public string Name { get; set; } = default!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<Inventory.Domain.Entities.SalesOrder> SalesOrders { get; set; } = new List<Inventory.Domain.Entities.SalesOrder>();
    }
}
