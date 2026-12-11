using EmployeeLeaveManagement.Models;

namespace EmployeeLeaveManagement.Services;

public interface ILeaveManagementService
{
    int CalculateWorkingDays(DateTime startDate, DateTime endDate);
    LeaveRequest ApplyLeave(int employeeId, LeaveType leaveType, DateTime startDate, DateTime endDate, string reason);
    LeaveRequest ApproveLeave(int requestId, string? approverComments = null);
    LeaveRequest RejectLeave(int requestId, string rejectionReason);
    LeaveRequest CancelLeave(int requestId);
}
