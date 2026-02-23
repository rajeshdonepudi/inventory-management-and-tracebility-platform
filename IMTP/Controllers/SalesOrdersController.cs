using IMTP.Application.Features.SalesOrders.Commands.CreateSalesOrder;
using IMTP.Application.Features.SalesOrders.Commands.FulfillSalesOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesOrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMTPDbContext _context;

        public SalesOrdersController(IMediator mediator, IMTPDbContext context)
        {
            _mediator = mediator;
            _context = context;
        }

        [Authorize(Roles = "Admin,Manager,Viewer")]
        [HttpGet]
        public async Task<IActionResult> GetSalesOrders()
        {
            var orders = await _context.SalesOrders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Take(50)
                .Select(o => new 
                {
                    o.Id,
                    o.ExternalOrderId,
                    o.CustomerId,
                    o.Status,
                    o.CreatedAt,
                    o.FulfilledAt,
                    Items = o.Items.Select(i => new { i.Id, i.ProductId, i.LocationId, i.Quantity, i.UnitPrice })
                })
                .ToListAsync();

            return Ok(orders);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateSalesOrder([FromBody] CreateSalesOrderRequest request)
        {
            var command = new CreateSalesOrderCommand(request.ExternalOrderId, request.CustomerId, request.Items);
            var orderId = await _mediator.Send(command);
            return Ok(new { Success = true, SalesOrderId = orderId });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("{id}/fulfill")]
        public async Task<IActionResult> FulfillSalesOrder(Guid id)
        {
            var command = new FulfillSalesOrderCommand(id);
            var result = await _mediator.Send(command);
            return Ok(new { Success = result });
        }
    }

    public class CreateSalesOrderRequest
    {
        public string ExternalOrderId { get; set; } = default!;
        public Guid CustomerId { get; set; }
        public List<SalesOrderItemDto> Items { get; set; } = new List<SalesOrderItemDto>();
    }
}
