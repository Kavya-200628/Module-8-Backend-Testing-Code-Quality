# Employee Leave Management – Unit Testing (Module 8 – Backend Testing & Code Quality)

## Project Overview
A clean, testable **.NET 8** solution demonstrating **Backend Testing & Code Quality** best practices for an **Employee Leave Management** domain. The solution separates core domain models, repository interfaces, and business logic (`EmployeeLeaveManagement`) from an automated **xUnit + Moq** test suite (`EmployeeLeaveManagement.Tests`) following the **Arrange–Act–Assert (AAA)** pattern.

## Features
- **Testable Clean Architecture**: Decouples business rules in `LeaveManagementService` from persistence via `ILeaveRepository`.
- **Business Rule Enforcement**:
  - Automatic working-day calculation excluding Saturdays and Sundays.
  - Leave balance validation across `Casual`, `Sick`, and `Earned` leave quotas.
  - Overlapping leave request detection.
  - Balance deduction upon approval and automatic balance restoration when an approved leave is cancelled.
- **Comprehensive Unit Test Suite**:
  - Parameterized `[Theory]` and `[InlineData]` tests for date calculations.
  - `[Fact]` tests for positive flows, boundary conditions, and exception assertions.
  - Mock verification (`Moq`) ensuring repository updates execute only when business rules succeed.

## Technologies Used
- **.NET 8.0 SDK**
- **xUnit (`2.9.2`)** – Unit testing framework
- **Moq (`4.20.72`)** – Mocking and interaction verification
- **Coverlet (`6.0.2`)** – Code coverage collector

## Folder Structure
```text
Module8-Employee-Leave-Management-Unit-Testing/
├── src/
│   └── EmployeeLeaveManagement/
│       ├── IRepository/
│       │   └── ILeaveRepository.cs             # Persistence interface abstraction
│       ├── Models/
│       │   ├── Employee.cs                     # Employee balances & domain methods
│       │   ├── LeaveRequest.cs                 # Leave application entity
│       │   ├── LeaveStatus.cs                  # Pending, Approved, Rejected, Cancelled
│       │   └── LeaveType.cs                    # Casual, Sick, Earned
│       ├── Services/
│       │   ├── ILeaveManagementService.cs      # Service contract
│       │   └── LeaveManagementService.cs       # Core leave workflow business logic
│       └── EmployeeLeaveManagement.csproj      # Core class library project
├── tests/
│   └── EmployeeLeaveManagement.Tests/
│       ├── LeaveManagementServiceTests.cs      # xUnit + Moq test suite
│       └── EmployeeLeaveManagement.Tests.csproj# Test project file
├── EmployeeLeaveManagement.sln                 # Multi-project solution file
├── .gitignore                                  # Standard .NET git ignore rules
└── README.md                                   # Setup & test execution guide
```

## Setup & Execution Instructions
1. Ensure the **.NET 8.0 SDK** is installed.
2. Open a terminal in `Module8-Employee-Leave-Management-Unit-Testing`.
3. Build and run all unit tests:
   ```bash
   dotnet build EmployeeLeaveManagement.sln
   dotnet test EmployeeLeaveManagement.sln --logger "console;verbosity=detailed"
   ```
