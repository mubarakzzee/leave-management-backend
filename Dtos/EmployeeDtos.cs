namespace Leave_Management.Dtos
{
    public class EmployeeDtos
    {
    }
    public record EmployeeListItemDto(int Id, string EmpNo, string FullName, string Department, string Role);
    public record PagedResult<T>(IEnumerable<T> Items, int Page, int PageSize, long Total);
}
