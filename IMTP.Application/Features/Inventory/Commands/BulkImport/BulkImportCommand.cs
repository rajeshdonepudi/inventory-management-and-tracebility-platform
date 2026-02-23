using IMTP.Contracts.Responses;
using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.BulkImport
{
    public class BulkImportCommand : IRequest
    {
        public string BatchReferenceId { get; }
        public string SourceSystem { get; }
        public string? CorrelationId { get; }
        public List<BulkImportItemDto> Items { get; }

        public BulkImportCommand(
            string batchReferenceId,
            string sourceSystem,
            string? correlationId,
            List<BulkImportItemDto> items)
        {
            BatchReferenceId = batchReferenceId;
            SourceSystem = sourceSystem;
            CorrelationId = correlationId;
            Items = items;
        }
    }

}
