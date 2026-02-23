namespace Inventory.Domain.Entities;

public class ReturnItem
{
    public Guid Id { get; set; }

    public Guid ReturnAuthorizationId { get; set; }
    public ReturnAuthorization ReturnAuthorization { get; set; } = default!;

    public Guid ProductId { get; set; }
    
    // Which location the physical inventory arrived at
    public Guid DestinationLocationId { get; set; }

    public int QuantityReceived { get; set; }
    
    // Any damage remarks or condition flags could go here
    public string? Condition { get; set; }
}
