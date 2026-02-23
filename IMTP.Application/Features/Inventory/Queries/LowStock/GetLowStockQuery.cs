using MediatR;

namespace IMTP.Application.Features.Inventory.Queries.LowStock
{
    public class GetLowStockQuery : IRequest<List<LowStockAlertDto>>
    {
        public int Threshold { get; }

        public GetLowStockQuery(int threshold = 10)
        {
            Threshold = threshold;
        }
    }

    public class LowStockAlertDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public string SKU { get; set; } = default!;
        public Guid LocationId { get; set; }
        public string LocationName { get; set; } = default!;
        public string LocationCode { get; set; } = default!;
        public int AvailableQuantity { get; set; }
        public int Threshold { get; set; }
    }
}
