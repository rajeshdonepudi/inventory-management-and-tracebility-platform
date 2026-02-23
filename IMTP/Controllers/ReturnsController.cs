using IMTP.Application.Features.Returns.Commands.ProcessReturn;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMTP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReturnsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReturnsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("process")]
        public async Task<IActionResult> ProcessReturn([FromBody] ProcessReturnRequest request)
        {
            var command = new ProcessReturnCommand(request.RmaNumber, request.OriginalSalesOrderId, request.Reason, request.Items);
            var returnId = await _mediator.Send(command);
            return Ok(new { Success = true, ReturnAuthorizationId = returnId });
        }
    }

    public class ProcessReturnRequest
    {
        public string RmaNumber { get; set; } = default!;
        public Guid? OriginalSalesOrderId { get; set; }
        public string? Reason { get; set; }
        public List<ProcessReturnItemDto> Items { get; set; } = new List<ProcessReturnItemDto>();
    }
}
