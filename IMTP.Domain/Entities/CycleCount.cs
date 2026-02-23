using IMTP.Domain.Enums;

namespace Inventory.Domain.Entities;

public class CycleCount
{
    public Guid Id { get; set; }

    public string CountReference { get; set; } = default!; // CC-2023-10
    public Guid LocationId { get; set; }

    public CycleCountStatusEnum Status { get; set; }

    // When the warehouse worker recorded the snapshot
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // User tracking
    public string CreatedBy { get; set; } = default!;
    public string? ApprovedBy { get; set; }

    public ICollection<CycleCountItem> Items { get; set; } = new List<CycleCountItem>();
}
