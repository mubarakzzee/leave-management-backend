using System.Linq;
using Leave_Management.Data;
using Leave_Management.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;


using Microsoft.EntityFrameworkCore;

namespace Leave_Management.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController(LmpDbContext db, IMemoryCache cache) : ControllerBase
    {
        // GET api/employees?page=1&pageSize=20&search=emp or name&dept=Engineering
        [HttpGet]
        [ResponseCache(Duration = 15, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "page", "pageSize", "search", "dept" })]
        public async Task<ActionResult<PagedResult<EmployeeListItemDto>>> Get(
            int page = 1, int pageSize = 20, string? search = null, string? dept = null)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var key = $"emp:list:{page}:{pageSize}:{search}:{dept}";
            if (cache.TryGetValue(key, out PagedResult<EmployeeListItemDto>? cached))
                return Ok(cached);

            var q = db.Employees.AsNoTracking().Where(e => e.IsActive);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(e => e.EmpNo.Contains(s) || e.FullName.Contains(s));
            }
            if (!string.IsNullOrWhiteSpace(dept))
            {
                q = q.Where(e => e.Department == dept);
            }

            var total = await q.LongCountAsync();
            var items = await q.OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeListItemDto(e.Id, e.EmpNo, e.FullName, e.Department, e.Role))
                .ToListAsync();

            var result = new PagedResult<EmployeeListItemDto>(items, page, pageSize, total);
            cache.Set(key, result, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromSeconds(30) });
            return Ok(result);
        }
    }

}





