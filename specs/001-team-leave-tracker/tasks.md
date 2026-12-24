# Tasks: Team Leave Tracker

**Input**: plan.md, spec.md, research.md, data-model.md, contracts/api.md, quickstart.md

**Tests**: required for business rules (constitution III). Write each test, see it fail, then code.
In C#, add only a `NotImplementedException` stub where a test would not otherwise compile.

API = `src/LeaveTracker.Api`, Tests = `tests/LeaveTracker.Tests`, UI = `src/LeaveTracker.Web/src/app`.
US1 = request leave and see balance. US2 = approve or reject.

## Phase 1: Setup

- [X] T001 Create LeaveTracker.slnx with `dotnet new sln -n LeaveTracker`
- [X] T002 `dotnet new webapi --use-controllers` in src/LeaveTracker.Api; remove WeatherForecast files and HTTPS redirection; add to solution
- [X] T003 Add EF Core 11 Sqlite and Design packages to API/LeaveTracker.Api.csproj
- [X] T004 Create xUnit project in tests/LeaveTracker.Tests; reference the API; add Mvc.Testing and EF Sqlite; remove UnitTest1.cs
- [X] T005 Pin API to http://localhost:5080 in API/Properties/launchSettings.json; add ConnectionStrings:LeaveTracker to API/appsettings.Development.json
- [X] T006 [P] Add local dotnet-ef tool in dotnet-tools.json
- [X] T007 [P] Scaffold src/LeaveTracker.Web with the npx command in the constitution
- [X] T008 Add src/LeaveTracker.Web/proxy.conf.json (/api to :5080) and set it in angular.json
- [X] T009 Build the solution and `npx ng build`; confirm no .db or nested .git in `git status`

## Phase 2: Foundation (blocks both stories)

- [ ] T010 [P] FixedTimeProvider in Tests/TestSupport/FixedTimeProvider.cs
- [ ] T011 [P] Enums in API/Domain/LeaveType.cs and LeaveStatus.cs (data-model.md `LeaveRequest.Type`, `LeaveRequest.Status`)
- [ ] T012 [P] Employee in API/Domain/Employee.cs (data-model.md `Employee.Id`, `Employee.Name`, `Employee.ManagerId`, `Employee.AnnualAllowance`)
- [ ] T013 [P] LeaveRequest in API/Domain/LeaveRequest.cs (data-model.md `LeaveRequest.Id`, `LeaveRequest.EmployeeId`, `LeaveRequest.StartDate`, `LeaveRequest.EndDate`, `LeaveRequest.Reason`, `LeaveRequest.WorkingDays`, `LeaveRequest.ManagerComment`, `LeaveRequest.CreatedAt`, `LeaveRequest.DecidedAt`)
- [ ] T014 LeaveTrackerDbContext in API/Data/LeaveTrackerDbContext.cs (string enums, concurrency token, index)
- [ ] T015 Wire DbContext, TimeProvider, controllers, JSON string enums and camelCase error keys in API/Program.cs
- [ ] T016 InitialCreate migration in API/Data/Migrations
- [ ] T017 SqliteTestDb and TestData builders in Tests/TestSupport
- [ ] T018 Write exception handler tests in Tests/Unit/ProblemDetailsExceptionHandlerTests.cs; see them fail
- [ ] T019 LeaveRuleException and ProblemDetailsExceptionHandler in API/Errors; register in Program.cs
- [ ] T020 CustomWebApplicationFactory in Tests/TestSupport
- [ ] T021 Write seeder tests in Tests/Unit/DbSeederTests.cs (single seed year); see them fail
- [ ] T022 DbSeeder in API/Data/DbSeeder.cs; migrate and seed in Development

**Checkpoint**: tests green; running the API creates leavetracker.db.

## Phase 3: US1 API (P1)

**Independent test**: US1 unit and integration tests pass with no US2 code.

- [ ] T023 [P] [US1] WorkingDays tests in Tests/Unit/WorkingDaysTests.cs
- [ ] T024 [P] [US1] Balance calculator tests in Tests/Unit/BalanceCalculatorTests.cs
- [ ] T025 [P] [US1] Employee service tests in Tests/Unit/EmployeeServiceTests.cs
- [ ] T026 [P] [US1] Submission rule tests (every rule in data-model.md, list order) in Tests/Unit/LeaveRequestServiceTests.cs
- [ ] T027 [P] [US1] API tests in Tests/Integration/LeaveApiTests.cs
- [ ] T028 [US1] Run tests and confirm Tests/ fails for the right reasons
- [ ] T029 [P] [US1] WorkingDays in API/Domain/WorkingDays.cs (data-model.md `LeaveRequest.WorkingDays`)
- [ ] T030 [P] [US1] DTOs in API/Contracts with nullable required fields (data-model.md `LeaveRequest.EmployeeId`, `LeaveRequest.StartDate`, `LeaveRequest.EndDate`, `LeaveRequest.Type`, `LeaveRequest.Reason`)
- [ ] T031 [US1] BalanceCalculator in API/Services/BalanceCalculator.cs
- [ ] T032 [US1] EmployeeService in API/Services/EmployeeService.cs
- [ ] T033 [US1] LeaveRequestService in API/Services/LeaveRequestService.cs (two-stage validation, per-employee submit lock)
- [ ] T034 [US1] EmployeesController and LeaveRequestsController in API/Controllers; register services

## Phase 4: Angular shell and My leave (US1)

**Independent test**: quickstart.md checks 1 to 7. This is the first demo.

- [ ] T035 [P] [US1] Specs for problemMessages and LeaveApiService in UI/core
- [ ] T036 [P] [US1] API types in UI/core/api.models.ts
- [ ] T037 [US1] UI/core/problem-messages.ts and leave-api.service.ts
- [ ] T038 [US1] UI/core/current-user.service.ts
- [ ] T039 [US1] App shell, person selector and routes in UI/app.ts, app.routes.ts, app.config.ts (with an Approvals placeholder)
- [ ] T040 [US1] My leave spec in UI/my-leave/my-leave.spec.ts
- [ ] T041 [US1] MyLeave component in UI/my-leave (balance, form, list, errors; reason maxlength per data-model.md `LeaveRequest.Reason`)
- [ ] T042 [US1] Run UI/ tests, build, and browser checks 1 to 7

## Phase 5: US2 API (P2)

**Independent test**: approval tests pass on data built by TestData.

- [ ] T043 [P] [US2] Approval rule tests in Tests/Unit/ApprovalServiceTests.cs
- [ ] T044 [P] [US2] API tests in Tests/Integration/ApprovalsApiTests.cs
- [ ] T045 [US2] Run tests and confirm Tests/ fails for the right reasons
- [ ] T046 [P] [US2] DTOs in API/Contracts (data-model.md `LeaveRequest.ManagerComment`)
- [ ] T047 [US2] ApprovalService in API/Services/ApprovalService.cs (guards, re-check, team count; data-model.md `LeaveRequest.DecidedAt`)
- [ ] T048 [US2] ManagersController and approve/reject actions in API/Controllers; register service

## Phase 6: Approvals page (US2)

**Independent test**: quickstart.md checks 8 to 10.

- [ ] T049 [US2] Approvals spec in UI/approvals/approvals.spec.ts
- [ ] T050 [US2] Approvals component in UI/approvals (list, warning, approve, reject, per-row errors)
- [ ] T051 [US2] Run UI/ tests, build, and browser checks 8 to 10

## Phase 7: Polish

- [ ] T052 [P] Search API/ for DateTime.Now, UtcNow, EnsureCreated and hard-coded connection strings
- [ ] T053 [P] Write README.md with screenshots and the spec-driven workflow
- [ ] T054 Update commands in CLAUDE.md; run all tests, builds and quickstart.md

## Dependencies

Phases run in order. US2 reuses the balance calculator and DTOs from US1. [P] tasks within a phase
touch different files. MVP = phases 1 to 4.
