namespace Leave_Management.Models
{

    public enum LeaveStatus { Pending = 0, Approved = 1, Rejected = 2 }
    public class LeaveRequest
    {

        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = default!;

        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string LeaveType { get; set; } = "Annual"; // Annual/Sick/Casual
        public string Reason { get; set; } = string.Empty;

        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? DecisionAtUtc { get; set; }

    }
}
