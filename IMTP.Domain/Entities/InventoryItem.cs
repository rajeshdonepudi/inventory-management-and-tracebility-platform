namespace Inventory.Domain.Entities;

public class InventoryItem
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }
    public Guid LocationId { get; set; }

    public int AvailableQuantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    
    // Total physical stock in the warehouse
    public int QuantityOnHand => AvailableQuantity + ReservedQuantity;

    public byte[] RowVersion { get; set; } = default!;

    public ICollection<InventoryTransaction> Transactions { get; set; }
        = new List<InventoryTransaction>();

    public ICollection<InventoryLot> Lots { get; set; }
        = new List<InventoryLot>();

    public void Deduct(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (AvailableQuantity < quantity)
            throw new InvalidOperationException("Insufficient available stock to deduct.");

        AvailableQuantity -= quantity;
    }

    public void Remove(int quantity) => Deduct(quantity);

    public void Add(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        AvailableQuantity += quantity;
    }

    public void Reserve(int quantity)
    {
        if (AvailableQuantity < quantity)
            throw new InvalidOperationException("Insufficient stock to reserve.");

        AvailableQuantity -= quantity;
        ReservedQuantity += quantity;
    }

    public void ReleaseReservation(int quantity)
    {
        if (ReservedQuantity < quantity)
            throw new InvalidOperationException("Invalid reservation release. Cannot release more than is reserved.");

        ReservedQuantity -= quantity;
        AvailableQuantity += quantity;
    }

    public void FulfillReservation(int quantity)
    {
        if (ReservedQuantity < quantity)
            throw new InvalidOperationException("Insufficient reserved stock to fulfill.");

        // Physically removes the stock that was previously reserved
        ReservedQuantity -= quantity;
    }
}


