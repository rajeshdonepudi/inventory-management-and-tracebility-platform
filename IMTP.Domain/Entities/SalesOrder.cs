using IMTP.Domain.Enums;

namespace Inventory.Domain.Entities;

public class SalesOrder
{
    public Guid Id { get; set; }
    
    // An external reference, like from an e-commerce platform
    public string ExternalOrderId { get; set; } = default!;
    
    // ID of the logical customer
    public Guid CustomerId { get; set; }

    // Navigation property
    public IMTP.Domain.Entities.Customer Customer { get; set; } = default!;

    public SalesOrderStatusEnum Status { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? ReservedAt { get; set; }
    public DateTime? FulfilledAt { get; set; }

    public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
}
