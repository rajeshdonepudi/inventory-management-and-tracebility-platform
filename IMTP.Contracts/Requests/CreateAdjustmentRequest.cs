namespace IMTP.Contracts.Requests
{
    public class CreateAdjustmentRequest
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }

        // Positive = Add
        // Negative = Deduct
        public int Quantity { get; set; }

        public string Reason { get; set; } = default!;
        public string RequestedBy { get; set; } = default!;
    }

}
