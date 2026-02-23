using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        private readonly IMTPDbContext _context;

        public AlertsController(IMTPDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin,Manager,Viewer")]
        [HttpGet]
        public async Task<IActionResult> GetActiveAlerts()
        {
            var alerts = await _context.SystemAlerts
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .Take(50) // Limit to top 50 active
                .Select(a => new 
                {
                    a.Id,
                    a.AlertType,
                    a.Message,
                    a.ProductId,
                    a.LocationId,
                    a.CreatedAt
                })
                .ToListAsync();

            return Ok(alerts);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("{id}/resolve")]
        public async Task<IActionResult> ResolveAlert(Guid id)
        {
            var alert = await _context.SystemAlerts.FindAsync(id);
            if (alert == null) return NotFound();

            alert.IsResolved = true;
            alert.ResolvedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { Success = true });
        }
    }
}
