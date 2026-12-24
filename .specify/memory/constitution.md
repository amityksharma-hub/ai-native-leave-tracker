# Team Leave Tracker Constitution

## Core Principles

### I. Fixed Technology Stack
C#, ASP.NET Core Web API on .NET 11, EF Core with SQLite, Angular 21 with standalone components,
and Microsoft.Extensions.AI with an OpenAI model for the Copilot. No other frameworks without asking.

### II. Thin Controllers, Service-Owned Rules
Controllers MUST stay thin. Business rules MUST live in services behind interfaces. Data access
MUST go through EF Core only. AI tools MUST call these services and MUST NOT query the database.

### III. Tests First for Business Rules
Backend tests use xUnit; Angular tests use the CLI default runner. Working days, balance, overlap,
submission, approval and Copilot guardrail rules MUST have tests written before the code and seen
to fail. Integration tests use SQLite in-memory, never the EF InMemory provider.

### IV. Validated Requests, ProblemDetails Errors
Every request MUST be validated at the API. Errors MUST be ProblemDetails with clear messages and
MUST NOT expose stack traces or internal details.

### V. Controllable Time
Services MUST use an injected TimeProvider, never DateTime.Now or UtcNow. "Today" is the local date.

### VI. Safe AI Actions
The Copilot MUST NOT change data without the user's explicit confirmation, enforced by code and
not only by the prompt. The server MUST fix the employee identity for every tool call. Dates,
working days and balances MUST be computed by application code, not by the model.

### VII. Simple POC
No authentication, email or deployment. Prefer simple over clever.

## Data and Secrets

- EF Core migrations for every schema change; no EnsureCreated; seed data for the POC.
- Connection string lives in appsettings.Development.json; *.db files are git-ignored.
- API keys MUST come from user-secrets or environment variables and MUST NOT be committed.

## Development Workflow

- One phase at a time; build and tests green before moving on; one commit per phase.
- Scaffold Angular with `npx @angular/cli@21 new LeaveTracker.Web --skip-git --defaults --ssr=false --style=css`.
- The EF tool is a local tool (dotnet-tools.json), not a global install.

## Governance

This constitution overrides other practices. Every plan MUST be checked against it and any
deviation justified in writing. Amendments follow semantic versioning.

**Version**: 1.0.0 | **Ratified**: 2026-12-24 | **Last Amended**: 2026-12-24
