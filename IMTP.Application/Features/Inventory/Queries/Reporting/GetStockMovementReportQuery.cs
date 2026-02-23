using IMTP.Contracts.Responses;
using MediatR;
namespace IMTP.Application.Features.Inventory.Queries.Reporting
{
    public class GetStockMovementReportQuery
        : IRequest<List<StockMovementReportDto>>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }
        public DateTime From { get; }
        public DateTime To { get; }

        public GetStockMovementReportQuery(
            Guid productId,
            Guid locationId,
            DateTime from,
            DateTime to)
        {
            ProductId = productId;
            LocationId = locationId;
            From = from;
            To = to;
        }
    }

}
