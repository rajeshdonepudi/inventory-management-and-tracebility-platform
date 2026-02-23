namespace Inventory.Domain.Entities;

public class CycleCountItem
{
    public Guid Id { get; set; }

    public Guid CycleCountId { get; set; }
    public CycleCount CycleCount { get; set; } = default!;

    public Guid ProductId { get; set; }

    // The current AvailableStock snapshot BEFORE the physical count
    public int ExpectedQuantity { get; set; }

    // What the warehouse worker actually found
    public int PhysicalQuantity { get; set; }
    
    // Automatically computed difference
    public int Variance => PhysicalQuantity - ExpectedQuantity;
}
