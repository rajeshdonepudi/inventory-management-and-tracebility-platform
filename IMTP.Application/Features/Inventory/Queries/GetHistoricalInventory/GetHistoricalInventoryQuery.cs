using MediatR;

namespace IMTP.Application.Features.Inventory.Queries.GetHistoricalInventory
{
    public class HistoricalInventoryResult
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public DateTime RequestedDate { get; set; }
        public int HistoricalAvailableQuantity { get; set; }
        public int TotalNetInflowPriorToDate { get; set; }
        public int TotalNetOutflowPriorToDate { get; set; }
    }

    public class GetHistoricalInventoryQuery : IRequest<HistoricalInventoryResult>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }
        public DateTime Date { get; }

        public GetHistoricalInventoryQuery(Guid productId, Guid locationId, DateTime date)
        {
            ProductId = productId;
            LocationId = locationId;
            Date = date;
        }
    }
}
