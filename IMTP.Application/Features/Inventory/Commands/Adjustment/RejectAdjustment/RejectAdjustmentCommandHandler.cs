using IMTP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Inventory.Commands.Adjustment.RejectAdjustment
{
    public class RejectAdjustmentCommandHandler
        : IRequestHandler<RejectAdjustmentCommand>
    {
        private readonly IMTPDbContext _context;

        public RejectAdjustmentCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task Handle(
            RejectAdjustmentCommand request,
            CancellationToken cancellationToken)
        {
            var adjustment = await _context.InventoryAdjustmentRequests
                .FirstOrDefaultAsync(x => x.Id == request.AdjustmentId,
                    cancellationToken);

            if (adjustment == null)
                throw new Exception("Adjustment not found.");

            if (adjustment.Status != AdjustmentStatusEnum.Pending)
                throw new InvalidOperationException("Adjustment already processed.");

            adjustment.Status = AdjustmentStatusEnum.Rejected;
            adjustment.RejectedBy = request.RejectedBy;
            adjustment.RejectedAt = DateTime.UtcNow;
            adjustment.RejectionReason = request.RejectionReason;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
