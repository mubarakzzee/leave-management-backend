using Leave_Management.Data;
using Leave_Management.Dtos;
using Leave_Management.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Leave_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeavesController(LmpDbContext db, IMemoryCache cache) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult> Create(LeaveCreateDto dto)
        {
            if (dto.EndDate < dto.StartDate) return BadRequest("EndDate must be >= StartDate");
            var emp = await db.Employees.FindAsync(dto.EmployeeId);
            if (emp is null) return NotFound("Employee not found");

            var entity = new LeaveRequest
            {
                EmployeeId = dto.EmployeeId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                LeaveType = dto.LeaveType,
                Reason = dto.Reason
            };

            db.LeaveRequests.Add(entity);
            await db.SaveChangesAsync();

            // Invalidate stats cache on write
            foreach (var k in _statsKeys) cache.Remove(k);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LeaveListItemDto>> GetById(int id)
        {
            var l = await db.LeaveRequests
                .Include(x => x.Employee)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (l is null) return NotFound();
            return new LeaveListItemDto(
                l.Id, l.EmployeeId, l.Employee.EmpNo, l.Employee.FullName, l.Employee.Department,
                l.StartDate, l.EndDate, l.LeaveType, l.Status, l.CreatedAtUtc);
        }

        // List with filters for Manager/Employee views
        // GET api/leaves?status=Pending&empNo=EMP000010&dept=Engineering&page=1&pageSize=20
        [HttpGet]
        [ResponseCache(Duration = 10, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "status", "empNo", "dept", "page", "pageSize" })]
        public async Task<ActionResult<PagedResult<LeaveListItemDto>>> List(
            LeaveStatus? status = null, string? empNo = null, string? dept = null, int page = 1, int pageSize = 20)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var q = db.LeaveRequests.Include(l => l.Employee).AsNoTracking();
            if (status.HasValue) q = q.Where(l => l.Status == status);
            if (!string.IsNullOrWhiteSpace(empNo)) q = q.Where(l => l.Employee.EmpNo == empNo);
            if (!string.IsNullOrWhiteSpace(dept)) q = q.Where(l => l.Employee.Department == dept);

            var total = await q.LongCountAsync();
            var items = await q.OrderByDescending(l => l.CreatedAtUtc)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(l => new LeaveListItemDto(
                    l.Id, l.EmployeeId, l.Employee.EmpNo, l.Employee.FullName, l.Employee.Department,
                    l.StartDate, l.EndDate, l.LeaveType, l.Status, l.CreatedAtUtc))
                .ToListAsync();

            return new PagedResult<LeaveListItemDto>(items, page, pageSize, total);
        }

        private static readonly string[] _statsKeys = [
            "stats:byDept:30d","stats:approvalRate:30d","stats:leaveType:30d"
        ];
    }
}
