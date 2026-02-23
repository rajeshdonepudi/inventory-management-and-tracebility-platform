using IMTP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Customers.Queries.GetCustomerScorecard
{
    public class GetCustomerScorecardQueryHandler : IRequestHandler<GetCustomerScorecardQuery, CustomerScorecardDto>
    {
        private readonly IMTPDbContext _context;

        public GetCustomerScorecardQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerScorecardDto> Handle(GetCustomerScorecardQuery request, CancellationToken cancellationToken)
        {
            var customer = await _context.Customers
                .Include(c => c.SalesOrders)
                    .ThenInclude(so => so.Items)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

            if (customer == null)
            {
                throw new Exception($"Customer with ID {request.CustomerId} not found.");
            }

            var totalOrders = customer.SalesOrders.Count;
            var completedOrders = customer.SalesOrders.Count(so => so.Status == SalesOrderStatusEnum.Fulfilled);
            
            // LTV based on the total sum of all order items quantity * price (or just count if pricing isn't heavily mapped)
            // SalesOrderItemDto in our commands had UnitPrice but Domain SalesOrderItem had it. Let's make sure SalesOrderItem has UnitPrice.
            // Oh wait, Does SalesOrderItem have UnitPrice? Let's check Domain entity later or assume true. 
            // In CreateSalesOrderCommandHandler we mapped it: UnitPrice = item.UnitPrice. So it's there.
            var lifetimeValue = customer.SalesOrders.SelectMany(so => so.Items).Sum(i => i.Quantity * i.UnitPrice);
            
            var lastOrderDate = customer.SalesOrders.OrderByDescending(so => so.CreatedAt).FirstOrDefault()?.CreatedAt;

            return new CustomerScorecardDto
            {
                CustomerId = customer.Id,
                CustomerName = customer.Name,
                TotalSalesOrders = totalOrders,
                CompletedOrders = completedOrders,
                LifetimeValue = lifetimeValue,
                LastOrderDate = lastOrderDate
            };
        }
    }
}
