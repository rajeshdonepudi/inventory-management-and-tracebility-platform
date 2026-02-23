using MediatR;

namespace IMTP.Application.Features.Customers.Queries.GetCustomerScorecard
{
    public class CustomerScorecardDto
    {
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = default!;
        public int TotalSalesOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal LifetimeValue { get; set; }
        public DateTime? LastOrderDate { get; set; }
    }

    public class GetCustomerScorecardQuery : IRequest<CustomerScorecardDto>
    {
        public Guid CustomerId { get; set; }

        public GetCustomerScorecardQuery(Guid customerId)
        {
            CustomerId = customerId;
        }
    }
}
