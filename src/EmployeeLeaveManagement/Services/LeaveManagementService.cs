using EmployeeLeaveManagement.IRepository;
using EmployeeLeaveManagement.Models;

namespace EmployeeLeaveManagement.Services;

/// <summary>
/// Core domain business logic for employee leave validation, working-day calculation, and approval workflows.
/// </summary>
public class LeaveManagementService : ILeaveManagementService
{
    private readonly ILeaveRepository _repository;

    public LeaveManagementService(ILeaveRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public int CalculateWorkingDays(DateTime startDate, DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
        {
            throw new ArgumentException("End date cannot be earlier than start date.");
        }

        int workingDays = 0;
        for (DateTime current = startDate.Date; current <= endDate.Date; current = current.AddDays(1))
        {
            if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
            {
                workingDays++;
            }
        }

        return workingDays;
    }

    public LeaveRequest ApplyLeave(int employeeId, LeaveType leaveType, DateTime startDate, DateTime endDate, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A valid reason is required for leave applications.", nameof(reason));
        }

        var employee = _repository.GetEmployeeById(employeeId)
            ?? throw new KeyNotFoundException($"Employee with ID {employeeId} was not found.");

        if (!employee.IsActive)
        {
            throw new InvalidOperationException("Inactive employees cannot apply for leave.");
        }

        int workingDays = CalculateWorkingDays(startDate, endDate);
        if (workingDays == 0)
        {
            throw new InvalidOperationException("Selected date range contains only weekend days.");
        }

        int availableBalance = employee.GetBalance(leaveType);
        if (workingDays > availableBalance)
        {
            throw new InvalidOperationException(
                $"Insufficient {leaveType} leave balance. Requested: {workingDays} day(s), Available: {availableBalance} day(s).");
        }

        bool hasOverlap = _repository.GetLeaveRequestsByEmployee(employeeId)
            .Any(existing =>
                (existing.Status == LeaveStatus.Pending || existing.Status == LeaveStatus.Approved) &&
                startDate.Date <= existing.EndDate.Date &&
                endDate.Date >= existing.StartDate.Date);

        if (hasOverlap)
        {
            throw new InvalidOperationException("Leave dates overlap with an existing pending or approved leave request.");
        }

        var request = new LeaveRequest
        {
            EmployeeId = employeeId,
            LeaveType = leaveType,
            StartDate = startDate.Date,
            EndDate = endDate.Date,
            WorkingDays = workingDays,
            Reason = reason.Trim(),
            Status = LeaveStatus.Pending
        };

        return _repository.AddLeaveRequest(request);
    }

    public LeaveRequest ApproveLeave(int requestId, string? approverComments = null)
    {
        var request = _repository.GetLeaveRequestById(requestId)
            ?? throw new KeyNotFoundException($"Leave request with ID {requestId} was not found.");

        if (request.Status != LeaveStatus.Pending)
        {
            throw new InvalidOperationException($"Only pending requests can be approved. Current status: {request.Status}.");
        }

        var employee = _repository.GetEmployeeById(request.EmployeeId)
            ?? throw new KeyNotFoundException($"Employee with ID {request.EmployeeId} was not found.");

        int currentBalance = employee.GetBalance(request.LeaveType);
        if (request.WorkingDays > currentBalance)
        {
            throw new InvalidOperationException("Employee no longer has sufficient leave balance for approval.");
        }

        employee.DeductBalance(request.LeaveType, request.WorkingDays);
        request.Status = LeaveStatus.Approved;
        request.ApproverComments = approverComments ?? "Approved";

        _repository.UpdateEmployee(employee);
        _repository.UpdateLeaveRequest(request);

        return request;
    }

    public LeaveRequest RejectLeave(int requestId, string rejectionReason)
    {
        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            throw new ArgumentException("Rejection reason must be provided.", nameof(rejectionReason));
        }

        var request = _repository.GetLeaveRequestById(requestId)
            ?? throw new KeyNotFoundException($"Leave request with ID {requestId} was not found.");

        if (request.Status != LeaveStatus.Pending)
        {
            throw new InvalidOperationException($"Only pending requests can be rejected. Current status: {request.Status}.");
        }

        request.Status = LeaveStatus.Rejected;
        request.ApproverComments = rejectionReason.Trim();
        _repository.UpdateLeaveRequest(request);

        return request;
    }

    public LeaveRequest CancelLeave(int requestId)
    {
        var request = _repository.GetLeaveRequestById(requestId)
            ?? throw new KeyNotFoundException($"Leave request with ID {requestId} was not found.");

        if (request.Status == LeaveStatus.Cancelled || request.Status == LeaveStatus.Rejected)
        {
            throw new InvalidOperationException($"Cannot cancel a request that is already {request.Status}.");
        }

        if (request.Status == LeaveStatus.Approved)
        {
            var employee = _repository.GetEmployeeById(request.EmployeeId)
                ?? throw new KeyNotFoundException($"Employee with ID {request.EmployeeId} was not found.");

            employee.RestoreBalance(request.LeaveType, request.WorkingDays);
            _repository.UpdateEmployee(employee);
        }

        request.Status = LeaveStatus.Cancelled;
        _repository.UpdateLeaveRequest(request);

        return request;
    }
}
