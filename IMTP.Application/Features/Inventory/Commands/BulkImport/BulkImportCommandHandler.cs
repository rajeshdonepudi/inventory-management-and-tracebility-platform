using IMTP.Domain.Enums;
using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.BulkImport
{
    public class BulkImportCommandHandler
    : IRequestHandler<BulkImportCommand>
    {
        private readonly IMediator _mediator;

        public BulkImportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Handle(
            BulkImportCommand request,
            CancellationToken cancellationToken)
        {
            foreach (var item in request.Items)
            {
                var sourceReference = $"{request.BatchReferenceId}-{Guid.NewGuid()}";

                if (item.Operation == BulkImportOperationEnum.Add)
                {
                    await _mediator.Send(new AddStockCommand(
                        item.ProductId,
                        item.LocationId,
                        item.Quantity,
                        sourceReference,
                        request.SourceSystem,
                        request.CorrelationId));
                }
                else
                {
                    await _mediator.Send(new DeductStockCommand(
                        item.ProductId,
                        item.LocationId,
                        item.Quantity,
                        sourceReference,
                        request.SourceSystem,
                        request.CorrelationId));
                }
            }

        }
    }
}
