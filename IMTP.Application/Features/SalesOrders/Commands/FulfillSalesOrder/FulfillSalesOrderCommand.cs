using MediatR;

namespace IMTP.Application.Features.SalesOrders.Commands.FulfillSalesOrder
{
    public class FulfillSalesOrderCommand : IRequest<bool>
    {
        public Guid SalesOrderId { get; }

        public FulfillSalesOrderCommand(Guid salesOrderId)
        {
            SalesOrderId = salesOrderId;
        }
    }
}
