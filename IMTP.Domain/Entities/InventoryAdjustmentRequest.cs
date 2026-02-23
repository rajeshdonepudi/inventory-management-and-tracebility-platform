using IMTP.Domain.Enums;

namespace Inventory.Domain.Entities;

public class InventoryAdjustmentRequest
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }
    public Guid LocationId { get; set; }

    public int Quantity { get; set; }  // Can be positive or negative
    public string Reason { get; set; } = default!;

    public AdjustmentStatusEnum Status { get; set; }

    public string RequestedBy { get; set; } = default!;
    public string? ApprovedBy { get; set; }

    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public string? RejectedBy { get; set; }
    public DateTime? RejectedAt { get; set; }
    public string? RejectionReason { get; set; }

}


