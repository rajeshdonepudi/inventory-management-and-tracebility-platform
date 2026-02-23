using MediatR;

public class DeductStockCommand : IRequest<int>
{
    public Guid ProductId { get; }
    public Guid LocationId { get; }
    public int Quantity { get; }
    public string SourceReferenceId { get; }
    public string SourceSystem { get; }
    public string? CorrelationId { get; }
    
    public string? LotNumber { get; }

    public DeductStockCommand(
        Guid productId,
        Guid locationId,
        int quantity,
        string sourceReferenceId,
        string sourceSystem,
        string? correlationId,
        string? lotNumber = null)
    {
        ProductId = productId;
        LocationId = locationId;
        Quantity = quantity;
        SourceReferenceId = sourceReferenceId;
        SourceSystem = sourceSystem;
        CorrelationId = correlationId;
        LotNumber = lotNumber;
    }
}

