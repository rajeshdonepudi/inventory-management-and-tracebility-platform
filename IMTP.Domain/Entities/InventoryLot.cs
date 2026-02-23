namespace Inventory.Domain.Entities;

public class InventoryLot
{
    public Guid Id { get; set; }

    public Guid InventoryItemId { get; set; }

    public string? LotNumber { get; set; }
    
    public string? SerialNumber { get; set; }

    public int Quantity { get; set; }

    public DateTime? ExpiryDate { get; set; }
    
    public DateTime? ManufactureDate { get; set; }

    public InventoryItem InventoryItem { get; set; } = default!;
}
