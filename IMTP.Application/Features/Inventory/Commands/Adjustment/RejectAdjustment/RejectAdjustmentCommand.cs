using MediatR;
namespace IMTP.Application.Features.Inventory.Commands.Adjustment.RejectAdjustment
{
    public class RejectAdjustmentCommand : IRequest
    {
        public Guid AdjustmentId { get; }
        public string RejectedBy { get; }
        public string? RejectionReason { get; }

        public RejectAdjustmentCommand(
            Guid adjustmentId,
            string rejectedBy,
            string? rejectionReason)
        {
            AdjustmentId = adjustmentId;
            RejectedBy = rejectedBy;
            RejectionReason = rejectionReason;
        }
    }
}
