using IMTP.Application.Features.Customers.Queries.GetCustomerScorecard;
using IMTP.Application.Features.Suppliers.Queries.GetSupplierScorecard;
using IMTP.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CrmController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMTPDbContext _context;

        public CrmController(IMediator mediator, IMTPDbContext context)
        {
            _mediator = mediator;
            _context = context;
        }

        // --- Customers ---

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return Ok(customers);
        }

        [HttpPost("customers")]
        public async Task<IActionResult> CreateCustomer([FromBody] Customer customer)
        {
            customer.Id = Guid.NewGuid();
            customer.CreatedAt = DateTime.UtcNow;
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);
        }

        [HttpGet("customers/{id}/scorecard")]
        public async Task<IActionResult> GetCustomerScorecard(Guid id)
        {
            var query = new GetCustomerScorecardQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // --- Suppliers ---

        [HttpGet("suppliers")]
        public async Task<IActionResult> GetSuppliers()
        {
            var suppliers = await _context.Suppliers
                .AsNoTracking()
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return Ok(suppliers);
        }

        [HttpPost("suppliers")]
        public async Task<IActionResult> CreateSupplier([FromBody] Supplier supplier)
        {
            supplier.Id = Guid.NewGuid();
            supplier.CreatedAt = DateTime.UtcNow;
            supplier.CreatedBy = User.Identity?.Name ?? "System";
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return Ok(supplier);
        }

        [HttpGet("suppliers/{id}/scorecard")]
        public async Task<IActionResult> GetSupplierScorecard(Guid id)
        {
            var query = new GetSupplierScorecardQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
