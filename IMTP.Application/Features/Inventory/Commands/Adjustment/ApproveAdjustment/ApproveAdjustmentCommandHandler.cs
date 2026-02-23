using IMTP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Commands.Adjustment.ApproveAdjustment
{
    public class ApproveAdjustmentCommandHandler
    : IRequestHandler<ApproveAdjustmentCommand>
    {
        private readonly IMTPDbContext _context;
        private readonly IMediator _mediator;

        public ApproveAdjustmentCommandHandler(
            IMTPDbContext context,
            IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task Handle(
            ApproveAdjustmentCommand request,
            CancellationToken cancellationToken)
        {
            var adjustment = await _context.InventoryAdjustmentRequests
                .FirstOrDefaultAsync(x => x.Id == request.AdjustmentId);

            if (adjustment == null)
                throw new Exception("Adjustment not found.");

            if (adjustment.Status != AdjustmentStatusEnum.Pending)
                throw new InvalidOperationException("Already processed.");

            if (adjustment.Quantity > 0)
            {
                await _mediator.Send(new AddStockCommand(
                    adjustment.ProductId,
                    adjustment.LocationId,
                    adjustment.Quantity,
                    $"ADJ-{adjustment.Id}",
                    "AdjustmentApproval",
                    null));
            }
            else
            {
                await _mediator.Send(new DeductStockCommand(
                    adjustment.ProductId,
                    adjustment.LocationId,
                    Math.Abs(adjustment.Quantity),
                    $"ADJ-{adjustment.Id}",
                    "AdjustmentApproval",
                    null));
            }

            adjustment.Status = AdjustmentStatusEnum.Approved;
            adjustment.ApprovedBy = request.ApprovedBy;
            adjustment.ApprovedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }

}
