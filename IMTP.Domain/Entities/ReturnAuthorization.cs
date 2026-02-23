using IMTP.Domain.Enums;

namespace Inventory.Domain.Entities;

public class ReturnAuthorization
{
    public Guid Id { get; set; }
    
    // E.g., RMA-10023
    public string RmaNumber { get; set; } = default!;
    
    // Link back to original SalesOrder (optional, for traceability)
    public Guid? OriginalSalesOrderId { get; set; }
    public SalesOrder? OriginalSalesOrder { get; set; }

    public ReturnStatusEnum Status { get; set; }
    public string? Reason { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }

    public ICollection<ReturnItem> Items { get; set; } = new List<ReturnItem>();
}
