using EmployeeLeaveManagement.IRepository;
using EmployeeLeaveManagement.Models;
using EmployeeLeaveManagement.Services;
using Moq;
using Xunit;

namespace EmployeeLeaveManagement.Tests;

/// <summary>
/// Comprehensive xUnit test suite verifying business rules, edge cases, and repository interactions using Moq.
/// </summary>
public class LeaveManagementServiceTests
{
    private readonly Mock<ILeaveRepository> _mockRepository;
    private readonly LeaveManagementService _sut;

    public LeaveManagementServiceTests()
    {
        _mockRepository = new Mock<ILeaveRepository>();
        _sut = new LeaveManagementService(_mockRepository.Object);
    }

    [Theory]
    [InlineData("2026-05-04", "2026-05-08", 5)]
    [InlineData("2026-05-04", "2026-05-10", 5)]
    [InlineData("2026-05-09", "2026-05-10", 0)]
    public void CalculateWorkingDays_ValidRanges_ExcludesWeekendsCorrectly(string start, string end, int expectedDays)
    {
        DateTime startDate = DateTime.Parse(start);
        DateTime endDate = DateTime.Parse(end);

        int actualDays = _sut.CalculateWorkingDays(startDate, endDate);

        Assert.Equal(expectedDays, actualDays);
    }

    [Fact]
    public void CalculateWorkingDays_EndDateBeforeStartDate_ThrowsArgumentException()
    {
        DateTime startDate = new(2026, 5, 10);
        DateTime endDate = new(2026, 5, 5);

        Assert.Throws<ArgumentException>(() => _sut.CalculateWorkingDays(startDate, endDate));
    }

    [Fact]
    public void ApplyLeave_ValidRequest_CreatesPendingLeaveRequest()
    {
        var employee = new Employee
        {
            EmployeeId = 1,
            FullName = "Kavya Krishnan",
            Department = "Engineering",
            CasualLeaveBalance = 10,
            SickLeaveBalance = 8,
            EarnedLeaveBalance = 15,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetEmployeeById(1)).Returns(employee);
        _mockRepository.Setup(r => r.GetLeaveRequestsByEmployee(1)).Returns(new List<LeaveRequest>());
        _mockRepository.Setup(r => r.AddLeaveRequest(It.IsAny<LeaveRequest>()))
            .Returns<LeaveRequest>(req =>
            {
                req.RequestId = 101;
                return req;
            });

        DateTime start = new(2026, 6, 1);
        DateTime end = new(2026, 6, 3);

        var result = _sut.ApplyLeave(1, LeaveType.Casual, start, end, "Family function");

        Assert.NotNull(result);
        Assert.Equal(101, result.RequestId);
        Assert.Equal(3, result.WorkingDays);
        Assert.Equal(LeaveStatus.Pending, result.Status);
        _mockRepository.Verify(r => r.AddLeaveRequest(It.IsAny<LeaveRequest>()), Times.Once);
    }

    [Fact]
    public void ApplyLeave_InsufficientBalance_ThrowsInvalidOperationException()
    {
        var employee = new Employee
        {
            EmployeeId = 2,
            FullName = "Arjun Nair",
            CasualLeaveBalance = 2,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetEmployeeById(2)).Returns(employee);

        DateTime start = new(2026, 6, 1);
        DateTime end = new(2026, 6, 5);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _sut.ApplyLeave(2, LeaveType.Casual, start, end, "Vacation"));

        Assert.Contains("Insufficient Casual leave balance", ex.Message);
        _mockRepository.Verify(r => r.AddLeaveRequest(It.IsAny<LeaveRequest>()), Times.Never);
    }

    [Fact]
    public void ApplyLeave_OverlappingApprovedDates_ThrowsInvalidOperationException()
    {
        var employee = new Employee { EmployeeId = 3, CasualLeaveBalance = 12, IsActive = true };
        var existingRequests = new List<LeaveRequest>
        {
            new()
            {
                RequestId = 50,
                EmployeeId = 3,
                StartDate = new DateTime(2026, 6, 10),
                EndDate = new DateTime(2026, 6, 12),
                Status = LeaveStatus.Approved
            }
        };

        _mockRepository.Setup(r => r.GetEmployeeById(3)).Returns(employee);
        _mockRepository.Setup(r => r.GetLeaveRequestsByEmployee(3)).Returns(existingRequests);

        Assert.Throws<InvalidOperationException>(() =>
            _sut.ApplyLeave(3, LeaveType.Casual, new DateTime(2026, 6, 11), new DateTime(2026, 6, 13), "Personal work"));
    }

    [Fact]
    public void ApproveLeave_PendingRequest_DeductsBalanceAndSetsStatusApproved()
    {
        var employee = new Employee { EmployeeId = 1, EarnedLeaveBalance = 12, IsActive = true };
        var request = new LeaveRequest
        {
            RequestId = 200,
            EmployeeId = 1,
            LeaveType = LeaveType.Earned,
            WorkingDays = 4,
            Status = LeaveStatus.Pending
        };

        _mockRepository.Setup(r => r.GetLeaveRequestById(200)).Returns(request);
        _mockRepository.Setup(r => r.GetEmployeeById(1)).Returns(employee);

        var approved = _sut.ApproveLeave(200, "Approved by Team Lead");

        Assert.Equal(LeaveStatus.Approved, approved.Status);
        Assert.Equal("Approved by Team Lead", approved.ApproverComments);
        Assert.Equal(8, employee.EarnedLeaveBalance);
        _mockRepository.Verify(r => r.UpdateEmployee(employee), Times.Once);
        _mockRepository.Verify(r => r.UpdateLeaveRequest(request), Times.Once);
    }

    [Fact]
    public void CancelLeave_ApprovedRequest_RestoresEmployeeLeaveBalance()
    {
        var employee = new Employee { EmployeeId = 1, SickLeaveBalance = 5, IsActive = true };
        var approvedRequest = new LeaveRequest
        {
            RequestId = 300,
            EmployeeId = 1,
            LeaveType = LeaveType.Sick,
            WorkingDays = 2,
            Status = LeaveStatus.Approved
        };

        _mockRepository.Setup(r => r.GetLeaveRequestById(300)).Returns(approvedRequest);
        _mockRepository.Setup(r => r.GetEmployeeById(1)).Returns(employee);

        var cancelled = _sut.CancelLeave(300);

        Assert.Equal(LeaveStatus.Cancelled, cancelled.Status);
        Assert.Equal(7, employee.SickLeaveBalance);
        _mockRepository.Verify(r => r.UpdateEmployee(employee), Times.Once);
        _mockRepository.Verify(r => r.UpdateLeaveRequest(approvedRequest), Times.Once);
    }

    [Fact]
    public void RejectLeave_EmptyReason_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _sut.RejectLeave(10, "   "));
    }
}
