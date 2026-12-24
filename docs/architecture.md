# Architecture

- Frontend: Angular SPA with two pages, "My leave" (form, list, balance, Copilot chat panel) and "Approvals". A person selector replaces login; employees see only My leave and the manager only Approvals.
- Backend: ASP.NET Core Web API (.NET 11): controllers, then services (business rules), then the EF Core DbContext. An agent layer (Microsoft.Extensions.AI) exposes the services as tools.
- Database: SQLite file leavetracker.db in the API folder, two tables:
  - Employees (Id, Name, ManagerId nullable, AnnualAllowance default 18)
  - LeaveRequests (Id, EmployeeId, StartDate, EndDate, Type, Reason, WorkingDays, Status, ManagerComment, CreatedAt, DecidedAt)
- Dates are DateOnly; Type and Status are stored as strings.
- Seed data: 1 manager, 4 employees, a few existing requests, all within one calendar year.
- Services take TimeProvider so tests can fix "today".
- Dev setup: Angular on :4200 proxies /api to the API on :5080 (proxy.conf.json).
- Tests: xUnit for services; API integration tests with WebApplicationFactory and SQLite in-memory; Angular tests with the CLI default runner.
