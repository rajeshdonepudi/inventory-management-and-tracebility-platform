
using IMTP.Application.Features.Inventory.Commands.Adjustment.ApproveAdjustment;
using IMTP.Application.Features.Inventory.Commands.Adjustment.CreateAdjustmentRequest;
using IMTP.Application.Features.Inventory.Commands.Adjustment.RejectAdjustment;
using IMTP.Application.Features.Inventory.Commands.BulkImport;
using IMTP.Application.Features.Inventory.Commands.ReleaseReservation;
using IMTP.Application.Features.Inventory.Commands.ReserveStock;
using IMTP.Application.Features.Inventory.Commands.FulfillReservation;
using IMTP.Application.Features.Inventory.Queries.GetInventory;
using IMTP.Application.Features.Inventory.Queries.LowStock;
using IMTP.Application.Features.Inventory.Queries.LowStock;
using IMTP.Application.Features.Inventory.Queries.Reporting;
using IMTP.Application.Features.Inventory.Commands.TransferStock;
using IMTP.Application.Features.Inventory.Queries;
using IMTP.Contracts.Requests;
using IMTP.Application.Features.Inventory.Queries.GetHistoricalInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMTP.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ── Read endpoints — any authenticated user ───────────────

        [HttpGet("{productId}/{locationId}")]
        public async Task<IActionResult> GetInventory(Guid productId, Guid locationId)
        {
            var result = await _mediator.Send(new GetInventoryQuery(productId, locationId));
            return Ok(result);
        }

        [HttpGet("report/movement")]
        public async Task<IActionResult> GetMovement(Guid productId, Guid locationId, DateTime from, DateTime to)
        {
            var result = await _mediator.Send(new GetStockMovementReportQuery(productId, locationId, from, to));
            return Ok(result);
        }

        [HttpGet("report/summary")]
        public async Task<IActionResult> GetSummary(Guid productId, Guid locationId, DateTime from, DateTime to)
        {
            var result = await _mediator.Send(new GetStockSummaryQuery(productId, locationId, from, to));
            return Ok(result);
        }

        [HttpGet("alerts/low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 10)
        {
            var result = await _mediator.Send(new GetLowStockQuery(threshold));
            return Ok(result);
        }

        // ── Metrics & Forecasting ─────────────────────────────────
        
        [HttpGet("metrics/global")]
        public async Task<IActionResult> GetGlobalMetrics()
        {
            var result = await _mediator.Send(new Application.Features.Inventory.Queries.Metrics.Global.GetGlobalMetricsQuery());
            return Ok(result);
        }

        [HttpGet("report/forecast")]
        public async Task<IActionResult> GetForecast([FromQuery] Guid productId, [FromQuery] Guid locationId, [FromQuery] int historyDays = 30)
        {
            var result = await _mediator.Send(new Application.Features.Inventory.Queries.Metrics.Forecast.GetInventoryForecastQuery(productId, locationId, historyDays));
            return Ok(result);
        }

        // ── Write endpoints — Manager or Admin only ───────────────

        [HttpGet("{productId}/{locationId}/lots")]
        public async Task<IActionResult> GetLots(Guid productId, Guid locationId)
        {
            var result = await _mediator.Send(new GetLotsQuery(productId, locationId));
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddStockRequest request)
        {
            var result = await _mediator.Send(
                new AddStockCommand(
                    request.ProductId, request.LocationId, request.Quantity,
                    request.SourceReferenceId, request.SourceSystem, request.CorrelationId,
                    request.LotNumber, request.SerialNumber, request.ExpiryDate, request.ManufactureDate));

            return Ok(new { Success = true, NewAvailableQuantity = result });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("deduct")]
        public async Task<IActionResult> Deduct([FromBody] DeductStockRequest request)
        {
            try
            {
                var result = await _mediator.Send(
                    new DeductStockCommand(
                        request.ProductId, request.LocationId, request.Quantity,
                        request.SourceReferenceId, request.SourceSystem, request.CorrelationId, 
                        request.LotNumber));

                return Ok(new { Success = true, NewAvailableQuantity = result });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("reserve")]
        public async Task<IActionResult> Reserve([FromBody] ReserveStockRequest request)
        {
            var result = await _mediator.Send(
                new ReserveStockCommand(
                    request.ProductId, request.LocationId, request.Quantity,
                    request.SourceReferenceId, request.SourceSystem, request.CorrelationId, request.RowVersion));

            return Ok(new { Success = true, NewAvailableQuantity = result });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("release")]
        public async Task<IActionResult> ReleaseReservation([FromBody] ReserveStockRequest request)
        {
            var result = await _mediator.Send(
                new ReleaseReservationCommand(
                    request.ProductId, request.LocationId, request.Quantity,
                    request.SourceReferenceId, request.SourceSystem, request.CorrelationId, request.RowVersion));

            return Ok(new { Success = true, NewAvailableQuantity = result });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("fulfill")]
        public async Task<IActionResult> FulfillReservation([FromBody] ReserveStockRequest request)
        {
            var result = await _mediator.Send(
                new FulfillReservationCommand(
                    request.ProductId, request.LocationId, request.Quantity,
                    request.SourceReferenceId, request.SourceSystem, request.CorrelationId, request.RowVersion));

            return Ok(new { Success = true, NewAvailableQuantity = result }); // Returns latest available qty
        }

        [Authorize(Roles = "Admin,Manager,Viewer")]
        [HttpGet("history")]
        public async Task<IActionResult> GetHistoricalInventory(
            [FromQuery] Guid productId, 
            [FromQuery] Guid locationId, 
            [FromQuery] DateTime date)
        {
            var query = new GetHistoricalInventoryQuery(productId, locationId, date);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("bulk-import")]
        public async Task<IActionResult> BulkImport([FromBody] BulkImportRequest request)
        {
            await _mediator.Send(new BulkImportCommand(
                request.BatchReferenceId, request.SourceSystem,
                request.CorrelationId, request.Items));
            return Ok(new { Success = true });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("transfer")]
        public async Task<IActionResult> TransferStock([FromBody] TransferStockRequest request)
        {
            var result = await _mediator.Send(
                new TransferStockCommand
                {
                    ProductId = request.ProductId,
                    SourceLocationId = request.SourceLocationId,
                    DestinationLocationId = request.DestinationLocationId,
                    Quantity = request.Quantity,
                    Reason = request.Reason,
                    CurrentUserId = User.Identity!.Name ?? "Admin"
                });

            return Ok(result);
        }

        // ── Adjustments ───────────────────────────────────────────

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("adjustment")]
        public async Task<IActionResult> CreateAdjustment([FromBody] CreateAdjustmentRequest request)
        {
            var id = await _mediator.Send(
                new CreateAdjustmentRequestCommand(
                    request.ProductId, request.LocationId,
                    request.Quantity, request.Reason, request.RequestedBy));

            return Ok(new { AdjustmentId = id });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("adjustment/{id}/approve")]
        public async Task<IActionResult> ApproveAdjustment(Guid id)
        {
            await _mediator.Send(new ApproveAdjustmentCommand(id, User.Identity!.Name ?? "Admin"));
            return Ok(new { Success = true });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("adjustment/{id}/reject")]
        public async Task<IActionResult> RejectAdjustment(Guid id, [FromBody] RejectAdjustmentRequest request)
        {
            await _mediator.Send(new RejectAdjustmentCommand(id, request.RejectedBy, request.RejectionReason));
            return Ok(new { Success = true });
        }

        // ── Financial Valuation ───────────────────────────────────────────────
        [HttpGet("valuation")]
        public async Task<IActionResult> GetValuation()
        {
            var result = await _mediator.Send(new GetInventoryValuationQuery());
            return Ok(result);
        }
    }
}
