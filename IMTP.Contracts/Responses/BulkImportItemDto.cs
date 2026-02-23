using IMTP.Domain.Enums;

namespace IMTP.Contracts.Responses
{
    public class BulkImportItemDto
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }

        public int Quantity { get; set; }

        // Optional: allow both add & deduct in one import
        public BulkImportOperationEnum Operation { get; set; }
    }
}
