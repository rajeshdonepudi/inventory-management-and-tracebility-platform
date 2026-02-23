namespace IMTP.Contracts.Requests
{
    public class ReserveStockRequest
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public int Quantity { get; set; }

        public string SourceReferenceId { get; set; } = default!;
        public string SourceSystem { get; } = default!;
        public string? CorrelationId { get; set; }
        public byte[]? RowVersion { get; set; }
    }
}
