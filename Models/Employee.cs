namespace Leave_Management.Models
{
    public class Employee
    {

        public int Id { get; set; }
        public string EmpNo { get; set; } = default!; // indexed unique code
        public string FullName { get; set; } = default!;
        public string Department { get; set; } = default!;
        public string Role { get; set; } = default!;
        public bool IsActive { get; set; } = true;

        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}
