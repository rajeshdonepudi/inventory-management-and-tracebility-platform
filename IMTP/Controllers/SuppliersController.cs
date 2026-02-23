using IMTP.Application.Features.Suppliers.Commands;
using IMTP.Application.Features.Suppliers.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMTP.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private string CurrentUser => User.Identity?.Name ?? "System";

        public SuppliersController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetSuppliers()
        {
            var result = await _mediator.Send(new GetSuppliersQuery());
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierRequest request)
        {
            var id = await _mediator.Send(new CreateSupplierCommand(
                request.Name,
                request.ContactEmail,
                request.Phone,
                request.Address,
                CurrentUser));
            return Ok(new { Id = id, Message = "Supplier created successfully." });
        }
    }

    public class CreateSupplierRequest
    {
        public string Name { get; set; } = default!;
        public string? ContactEmail { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
}
