using MediatR;

namespace IMTP.Application.Features.SalesOrders.Commands.CreateSalesOrder
{
    public class SalesOrderItemDto
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CreateSalesOrderCommand : IRequest<Guid>
    {
        public string ExternalOrderId { get; }
        public Guid CustomerId { get; }
        public List<SalesOrderItemDto> Items { get; }

        public CreateSalesOrderCommand(string externalOrderId, Guid customerId, List<SalesOrderItemDto> items)
        {
            ExternalOrderId = externalOrderId;
            CustomerId = customerId;
            Items = items ?? new List<SalesOrderItemDto>();
        }
    }
}
