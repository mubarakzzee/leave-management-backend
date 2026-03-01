using Leave_Management.Models;
namespace Leave_Management.Dtos
{
    public class LeaveDtos
    {
    }

    public record LeaveCreateDto(int EmployeeId, DateOnly StartDate, DateOnly EndDate, string LeaveType, string Reason);
    public record LeaveDecisionDto(int LeaveRequestId, LeaveStatus Status);
    public record LeaveListItemDto(
        int Id, int EmployeeId, string EmpNo, string EmployeeName, string Department,
        DateOnly StartDate, DateOnly EndDate, string LeaveType, LeaveStatus Status, DateTime CreatedAtUtc);
}
