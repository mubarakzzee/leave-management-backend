using Leave_Management.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Leave_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController(LmpDbContext db, IMemoryCache cache) : ControllerBase
    {
        // HR dashboard: approvals by dept over last 30 days
        [HttpGet("by-department")]
        [ResponseCache(Duration = 30, Location = ResponseCacheLocation.Any)]
        public async Task<ActionResult<object>> ByDepartment()
        {
            var key = "stats:byDept:30d";
            if (cache.TryGetValue(key, out object? cached)) return Ok(cached!);

            var cutoff = DateTime.UtcNow.AddDays(-30);
            var data = await db.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.CreatedAtUtc >= cutoff)
                .GroupBy(l => new { l.Employee.Department, l.Status })
                .Select(g => new { g.Key.Department, g.Key.Status, Count = g.Count() })
                .ToListAsync();

            cache.Set(key, data, TimeSpan.FromSeconds(60));
            return Ok(data);
        }

        // Approval rate (last 30 days)
        [HttpGet("approval-rate")]
        [ResponseCache(Duration = 30, Location = ResponseCacheLocation.Any)]
        public async Task<ActionResult<object>> ApprovalRate()
        {
            var key = "stats:approvalRate:30d";
            if (cache.TryGetValue(key, out object? cached)) return Ok(cached!);

            var cutoff = DateTime.UtcNow.AddDays(-30);
            var total = await db.LeaveRequests.CountAsync(l => l.CreatedAtUtc >= cutoff);
            var approved = await db.LeaveRequests.CountAsync(l => l.CreatedAtUtc >= cutoff && l.Status == Models.LeaveStatus.Approved);

            var result = new { Total = total, Approved = approved, Rate = total == 0 ? 0 : (double)approved / total };
            cache.Set(key, result, TimeSpan.FromSeconds(60));
            return Ok(result);
        }

        // Distribution by leave type
        [HttpGet("by-type")]
        [ResponseCache(Duration = 30, Location = ResponseCacheLocation.Any)]
        public async Task<ActionResult<object>> ByType()
        {
            var key = "stats:leaveType:30d";
            if (cache.TryGetValue(key, out object? cached)) return Ok(cached!);

            var cutoff = DateTime.UtcNow.AddDays(-30);
            var data = await db.LeaveRequests
                .Where(l => l.CreatedAtUtc >= cutoff)
                .GroupBy(l => l.LeaveType)
                .Select(g => new { LeaveType = g.Key, Count = g.Count() })
                .ToListAsync();

            cache.Set(key, data, TimeSpan.FromSeconds(60));
            return Ok(data);
        }
    }
}
