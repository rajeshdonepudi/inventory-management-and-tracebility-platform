using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.Adjustment.CreateAdjustmentRequest
{
    public class CreateAdjustmentRequestCommand : IRequest<Guid>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }
        public int Quantity { get; }
        public string Reason { get; }
        public string RequestedBy { get; }

        public CreateAdjustmentRequestCommand(
            Guid productId,
            Guid locationId,
            int quantity,
            string reason,
            string requestedBy)
        {
            ProductId = productId;
            LocationId = locationId;
            Quantity = quantity;
            Reason = reason;
            RequestedBy = requestedBy;
        }
    }

}
