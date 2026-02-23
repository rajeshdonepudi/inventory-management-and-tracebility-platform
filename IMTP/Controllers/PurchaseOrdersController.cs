using IMTP.Application.Features.PurchaseOrders.Commands;
using IMTP.Application.Features.PurchaseOrders.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMTP.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/purchase-orders")]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private string CurrentUser => User.Identity?.Name ?? "System";

        public PurchaseOrdersController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders()
        {
            var result = await _mediator.Send(new GetPurchaseOrdersQuery());
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("auto-reorder")]
        public async Task<IActionResult> TriggerAutoReorder()
        {
            var result = await _mediator.Send(new IMTP.Application.Features.PurchaseOrders.Commands.GenerateAutoReorder.GenerateAutoReorderCommand(CurrentUser));
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request)
        {
            var cmd = new CreatePurchaseOrderCommand
            {
                SupplierId = request.SupplierId,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Notes = request.Notes,
                CreatedBy = CurrentUser,
                Lines = request.Lines.Select(l => new PurchaseOrderLineInput
                {
                    ProductId = l.ProductId,
                    LocationId = l.LocationId,
                    OrderedQuantity = l.OrderedQuantity,
                    UnitCost = l.UnitCost,
                    Notes = l.Notes
                }).ToList()
            };

            var id = await _mediator.Send(cmd);
            return Ok(new { Id = id, Message = "Purchase Order created successfully." });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("{id}/receive")]
        public async Task<IActionResult> ReceivePurchaseOrder(Guid id)
        {
            await _mediator.Send(new ReceivePurchaseOrderCommand(id, CurrentUser));
            return Ok(new { Success = true, Message = "Purchase Order received. Stock has been updated." });
        }
    }

    public class CreatePurchaseOrderRequest
    {
        public Guid SupplierId { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string? Notes { get; set; }
        public List<PurchaseOrderLineRequest> Lines { get; set; } = new();
    }

    public class PurchaseOrderLineRequest
    {
        public Guid ProductId { get; set; }
        public Guid LocationId { get; set; }
        public int OrderedQuantity { get; set; }
        public decimal UnitCost { get; set; }
        public string? Notes { get; set; }
    }
}
