using IMTP.Domain.Common;

namespace Inventory.Domain.Entities;

public class Product : BaseEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;
    public string SKU { get; set; } = default!;
    public string? Barcode { get; set; }

    public bool IsActive { get; set; } = true;

    // Optional category
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Auto-Reorder Settings
    public Guid? DefaultSupplierId { get; set; }
    public IMTP.Domain.Entities.Supplier? DefaultSupplier { get; set; }
    
    public int ReorderPoint { get; set; } = 10;
    public int TargetStockLevel { get; set; } = 50;

    public ICollection<InventoryItem> InventoryItems { get; set; }
        = new List<InventoryItem>();
}