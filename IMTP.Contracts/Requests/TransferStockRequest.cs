namespace IMTP.Contracts.Requests
{
    public class TransferStockRequest
    {
        public Guid ProductId { get; set; }
        public Guid SourceLocationId { get; set; }
        public Guid DestinationLocationId { get; set; }
        public int Quantity { get; set; }
        public string? Reason { get; set; }
    }
}
