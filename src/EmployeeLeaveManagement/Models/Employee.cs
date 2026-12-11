namespace EmployeeLeaveManagement.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int CasualLeaveBalance { get; set; }
    public int SickLeaveBalance { get; set; }
    public int EarnedLeaveBalance { get; set; }
    public bool IsActive { get; set; } = true;

    public int GetBalance(LeaveType leaveType) => leaveType switch
    {
        LeaveType.Casual => CasualLeaveBalance,
        LeaveType.Sick => SickLeaveBalance,
        LeaveType.Earned => EarnedLeaveBalance,
        _ => throw new ArgumentOutOfRangeException(nameof(leaveType), "Unsupported leave type.")
    };

    public void DeductBalance(LeaveType leaveType, int days)
    {
        if (days <= 0)
            throw new ArgumentException("Days to deduct must be greater than zero.", nameof(days));

        switch (leaveType)
        {
            case LeaveType.Casual:
                CasualLeaveBalance -= days;
                break;
            case LeaveType.Sick:
                SickLeaveBalance -= days;
                break;
            case LeaveType.Earned:
                EarnedLeaveBalance -= days;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(leaveType), "Unsupported leave type.");
        }
    }

    public void RestoreBalance(LeaveType leaveType, int days)
    {
        if (days <= 0)
            throw new ArgumentException("Days to restore must be greater than zero.", nameof(days));

        switch (leaveType)
        {
            case LeaveType.Casual:
                CasualLeaveBalance += days;
                break;
            case LeaveType.Sick:
                SickLeaveBalance += days;
                break;
            case LeaveType.Earned:
                EarnedLeaveBalance += days;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(leaveType), "Unsupported leave type.");
        }
    }
}
