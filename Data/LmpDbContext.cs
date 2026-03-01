using Leave_Management.Models;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management.Data
{
    public class LmpDbContext : DbContext
    {
        public LmpDbContext(DbContextOptions<LmpDbContext> options) : base(options) { }

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Employee>()
                .HasIndex(e => e.EmpNo)
                .IsUnique();
            b.Entity<Employee>()
                .HasIndex(e => e.Department);
            b.Entity<LeaveRequest>()
                .HasIndex(l => new { l.EmployeeId, l.Status });
            b.Entity<LeaveRequest>()
                .HasIndex(l => new { l.StartDate, l.EndDate });

            // Small seed for demo (you can bump to thousands quickly)
            b.Entity<Employee>().HasData(
                Enumerable.Range(1, 50).Select(i => new Employee
                {
                    Id = i,
                    EmpNo = $"EMP{i:000000}",
                    FullName = $"Employee {i}",
                    Department = (i % 4) switch
                    {
                        0 => "Engineering",
                        1 => "HR",
                        2 => "Finance",
                        _ => "Sales"
                    },
                    Role = (i % 4) switch
                    {
                        0 => "SDE",
                        1 => "HR Exec",
                        2 => "Analyst",
                        _ => "AE"
                    },
                    IsActive = true
                })
            );
        }

    }
}
