using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.Adjustment.ApproveAdjustment
{
    public class ApproveAdjustmentCommand : IRequest
    {
        public Guid AdjustmentId { get; }
        public string ApprovedBy { get; }

        public ApproveAdjustmentCommand(Guid adjustmentId, string approvedBy)
        {
            AdjustmentId = adjustmentId;
            ApprovedBy = approvedBy;
        }
    }

}
