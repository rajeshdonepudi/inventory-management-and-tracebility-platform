using IMTP.Domain.Enums;

namespace Inventory.Domain.Entities;

public class InventoryTransaction
{
    public Guid Id { get; set; }

    public Guid InventoryItemId { get; set; }

    public Guid ProductId { get; set; }
    public Guid LocationId { get; set; }
    
    public Guid? InventoryLotId { get; set; }

    public int QuantityChange { get; set; }

    public int BeforeQuantity { get; set; }
    public int AfterQuantity { get; set; }

    public InventoryTransactionTypeEnum TransactionType { get; set; }

    public string SourceReferenceId { get; set; } = default!;
    public string? Reason { get; set; }

    public string? CorrelationId { get; set; }
    public string? SourceSystem { get; set; }

    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = default!;

    public InventoryItem InventoryItem { get; set; } = default!;
}