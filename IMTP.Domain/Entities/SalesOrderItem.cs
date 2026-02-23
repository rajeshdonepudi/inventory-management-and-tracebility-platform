namespace Inventory.Domain.Entities;

public class SalesOrderItem
{
    public Guid Id { get; set; }
    
    public Guid SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = default!;

    public Guid ProductId { get; set; }
    
    // The warehouse this item should ship from
    public Guid LocationId { get; set; }

    public int Quantity { get; set; }
    
    // Price at the time of order
    public decimal UnitPrice { get; set; }
}
