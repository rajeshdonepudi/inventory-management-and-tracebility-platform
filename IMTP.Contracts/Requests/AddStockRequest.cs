namespace IMTP.Contracts.Requests
{
    public class AddStockRequest
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public int Quantity { get; set; }

        public string SourceReferenceId { get; set; } = default!;
        public string SourceSystem { get; set; } = default!;
        public string? CorrelationId { get; set; }
        
        // Lot Tracking
        public string? LotNumber { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
    }

}
