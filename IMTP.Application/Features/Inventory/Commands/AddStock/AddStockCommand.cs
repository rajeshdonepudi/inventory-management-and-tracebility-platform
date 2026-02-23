using MediatR;

public class AddStockCommand : IRequest<int>
{
    public Guid ProductId { get; }
    public Guid LocationId { get; }
    public int Quantity { get; }
    public string SourceReferenceId { get; }
    public string SourceSystem { get; }
    public string? CorrelationId { get; }
    
    // Lot Tracking
    public string? LotNumber { get; }
    public string? SerialNumber { get; }
    public DateTime? ExpiryDate { get; }
    public DateTime? ManufactureDate { get; }

    public AddStockCommand(
        Guid productId,
        Guid locationId,
        int quantity,
        string sourceReferenceId,
        string sourceSystem,
        string? correlationId,
        string? lotNumber = null,
        string? serialNumber = null,
        DateTime? expiryDate = null,
        DateTime? manufactureDate = null)
    {
        ProductId = productId;
        LocationId = locationId;
        Quantity = quantity;
        SourceReferenceId = sourceReferenceId;
        SourceSystem = sourceSystem;
        CorrelationId = correlationId;
        
        LotNumber = lotNumber;
        SerialNumber = serialNumber;
        ExpiryDate = expiryDate;
        ManufactureDate = manufactureDate;
    }
}

