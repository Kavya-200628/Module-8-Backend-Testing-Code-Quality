using EmployeeLeaveManagement.Models;

namespace EmployeeLeaveManagement.IRepository;

/// <summary>
/// Repository interface abstraction enabling isolated unit testing with Moq.
/// </summary>
public interface ILeaveRepository
{
    Employee? GetEmployeeById(int employeeId);
    void UpdateEmployee(Employee employee);
    LeaveRequest? GetLeaveRequestById(int requestId);
    IReadOnlyList<LeaveRequest> GetLeaveRequestsByEmployee(int employeeId);
    LeaveRequest AddLeaveRequest(LeaveRequest request);
    void UpdateLeaveRequest(LeaveRequest request);
}
