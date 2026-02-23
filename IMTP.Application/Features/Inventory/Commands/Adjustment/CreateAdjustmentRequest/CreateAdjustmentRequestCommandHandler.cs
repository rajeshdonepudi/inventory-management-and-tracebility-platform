using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.Adjustment.CreateAdjustmentRequest
{
    public class CreateAdjustmentRequestCommandHandler
    : IRequestHandler<CreateAdjustmentRequestCommand, Guid>
    {
        private readonly IMTPDbContext _context;

        public CreateAdjustmentRequestCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(
            CreateAdjustmentRequestCommand request,
            CancellationToken cancellationToken)
        {
            var adjustment = new InventoryAdjustmentRequest
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                Quantity = request.Quantity,
                Reason = request.Reason,
                RequestedBy = request.RequestedBy,
                RequestedAt = DateTime.UtcNow,
                Status = AdjustmentStatusEnum.Pending
            };

            _context.InventoryAdjustmentRequests.Add(adjustment);

            await _context.SaveChangesAsync(cancellationToken);

            return adjustment.Id;
        }
    }

}
