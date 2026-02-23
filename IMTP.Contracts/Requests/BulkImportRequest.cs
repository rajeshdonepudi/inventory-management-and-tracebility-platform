using IMTP.Contracts.Responses;

namespace IMTP.Contracts.Requests
{
    public class BulkImportRequest
    {
        // Batch-level metadata
        public string BatchReferenceId { get; set; } = default!;
        public string SourceSystem { get; set; } = default!;
        public string? CorrelationId { get; set; }

        // The actual inventory changes
        public List<BulkImportItemDto> Items { get; set; } = new();
    }

}
