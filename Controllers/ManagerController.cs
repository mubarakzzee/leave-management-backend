using Leave_Management.Data;
using Leave_Management.Dtos;
using Leave_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Leave_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManagerController(LmpDbContext db, IMemoryCache cache) : ControllerBase
    {
        [HttpPost("decide")]
        public async Task<ActionResult> Decide(LeaveDecisionDto dto)
        {
            var leave = await db.LeaveRequests.FindAsync(dto.LeaveRequestId);
            if (leave is null) return NotFound();

            leave.Status = dto.Status;
            leave.DecisionAtUtc = DateTime.UtcNow;

            await db.SaveChangesAsync();

            // bust stats cache after decision
            cache.Remove("stats:approvalRate:30d");
            cache.Remove("stats:byDept:30d");

            return NoContent();
        }
    }
}
