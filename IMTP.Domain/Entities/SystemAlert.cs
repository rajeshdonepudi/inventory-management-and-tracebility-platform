namespace Inventory.Domain.Entities;

public class SystemAlert
{
    public Guid Id { get; set; }
    public string AlertType { get; set; } = default!; // e.g., "LowStock", "AbnormalVelocity"
    public string Message { get; set; } = default!;
    
    // Optional references
    public Guid? ProductId { get; set; }
    public Guid? LocationId { get; set; }

    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
