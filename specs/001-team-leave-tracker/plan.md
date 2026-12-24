# Implementation Plan: Team Leave Tracker

**Branch**: `001-team-leave-tracker` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Employees request leave and see their balance; a manager approves or rejects. An ASP.NET Core
Web API holds all rules in services over EF Core and SQLite; an Angular SPA provides "My leave"
and "Approvals".

## Technical Context

**Language/Version**: C# on .NET 11 (SDK 11.0.101); TypeScript with Angular 21
**Primary Dependencies**: ASP.NET Core Web API (controllers), EF Core 11 SQLite
**Storage**: SQLite file `leavetracker.db`
**Testing**: xUnit, WebApplicationFactory, SQLite in-memory; Angular CLI default runner (Vitest)
**Target Platform**: local Windows development machine
**Project Type**: web application (API + SPA)
**Performance Goals**: none beyond an immediate-feeling UI
**Constraints**: no login, email, holidays, half days or deployment
**Scale/Scope**: about 20 people, two screens, seven endpoints

## Constitution Check

| Principle | Result | How |
|---|---|---|
| I Fixed stack | Pass | Only the listed technologies |
| II Thin controllers | Pass | One service call per action |
| III Tests first | Pass | Rule tests precede rule code |
| IV ProblemDetails | Pass | One exception handler |
| V TimeProvider | Pass | Injected everywhere |
| VI Safe AI actions | N/A | No AI in this feature; services stay reusable for it |
| VII Simple POC | Pass | No extra layers |
| Data and secrets | Pass | Migrations; connection string in appsettings.Development.json |

Re-checked after design: unchanged. Complexity Tracking is empty.

## Project Structure

```text
LeaveTracker.slnx
dotnet-tools.json
src/LeaveTracker.Api/
  Controllers/  Services/  Contracts/  Domain/  Data/  Errors/
src/LeaveTracker.Web/src/app/
  core/  my-leave/  approvals/
tests/LeaveTracker.Tests/
  Unit/  Integration/  TestSupport/
```

**Structure Decision**: one API project with folders; no separate class libraries.

## Phases

1. Setup and foundation
2. API for user story 1
3. Angular shell and My leave page (first demo)
4. API for user story 2
5. Approvals page
6. Polish
