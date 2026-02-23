namespace IMTP.Contracts.Requests
{
    public class RejectAdjustmentRequest
    {
        public string RejectedBy { get; set; } = default!;
        public string? RejectionReason { get; set; }
    }

}
