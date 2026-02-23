using IMTP.Application.Features.CycleCounts.Commands.RecordCycleCount;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMTP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CycleCountsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CycleCountsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("record")]
        public async Task<IActionResult> RecordCycleCount([FromBody] RecordCycleCountRequest request)
        {
            var command = new RecordCycleCountCommand(request.CountReference, request.LocationId, request.Items);
            var cycleCountId = await _mediator.Send(command);
            return Ok(new { Success = true, CycleCountId = cycleCountId });
        }
    }

    public class RecordCycleCountRequest
    {
        public string CountReference { get; set; } = default!;
        public Guid LocationId { get; set; }
        public List<CycleCountItemDto> Items { get; set; } = new List<CycleCountItemDto>();
    }
}
