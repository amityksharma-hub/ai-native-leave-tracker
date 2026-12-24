# Team Leave Tracker

A small leave app built spec-first with [Claude Code](https://claude.com/claude-code) and
[GitHub Spec Kit](https://github.com/github/spec-kit): employees request leave and see their balance,
and a manager approves or rejects it.

## Screens

**Manager: pending requests, with a warning when teammates are already off**

![Approvals page](docs/images/approvals.jpg)

**Employee: balance, request form and clear refusals**

![My leave page](docs/images/my-leave.jpg)

The demo data is dated January 2027 (all seeded requests stay in one calendar year), while the
balance card shows the current year, 2026.

## What it does

- Counts working days Monday to Friday.
- Refuses past dates, overlaps, weekend-only ranges, requests spanning two years and Annual
  requests over the balance.
- Submission counts Approved and Pending days; approval re-checks against Approved days only.
- Only the employee's manager can decide, and only once.
- Two simultaneous submits or approvals cannot overdraw a balance.

There is no login: a person selector stands in for it. This is a proof of concept.

## Stack

ASP.NET Core Web API (.NET 11), EF Core with SQLite, Angular 21, xUnit and Vitest.

```
Angular (:4200) --/api proxy--> Web API (:5080) --> services (rules) --> EF Core --> SQLite
```

## Run it

Needs the .NET 11 SDK and Node.js. In two terminals, from the repository root:

```
dotnet run --project src/LeaveTracker.Api
```

```
npm install --prefix src/LeaveTracker.Web
npm start --prefix src/LeaveTracker.Web
```

Open http://localhost:4200. The database is created and seeded on first run; delete
`src/LeaveTracker.Api/leavetracker.db` to reset it.

## Test it

```
dotnet test LeaveTracker.slnx
npm test --prefix src/LeaveTracker.Web -- --watch=false
```

## How it was built

Each step produced a document that was reviewed before the next one started.

| Step | Output |
|---|---|
| User stories | [docs/](docs) |
| Project rules | [constitution](.specify/memory/constitution.md) |
| Specification | [spec.md](specs/001-team-leave-tracker/spec.md) |
| Technical plan and API contract | [plan.md](specs/001-team-leave-tracker/plan.md), [api.md](specs/001-team-leave-tracker/contracts/api.md) |
| Task list | [tasks.md](specs/001-team-leave-tracker/tasks.md) |
| Implementation | One commit per phase, business rules tested before they were written |

## Next

An AI Leave Copilot ([user story](docs/user-story-3.md)): request leave by chat, with confirmation
enforced by code.
