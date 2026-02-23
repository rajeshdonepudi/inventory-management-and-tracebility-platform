namespace IMTP.Contracts.Requests
{
    public class DeductStockRequest
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public int Quantity { get; set; }

        public string SourceReferenceId { get; set; } = default!;
        public string SourceSystem { get; set; } = default!;

        public string? CorrelationId { get; set; }
        public string? LotNumber { get; set; }
    }

}
