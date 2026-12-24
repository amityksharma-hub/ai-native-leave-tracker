# Team Leave Tracker

A small leave app built spec-first with [Claude Code](https://claude.com/claude-code) and
[GitHub Spec Kit](https://github.com/github/spec-kit): employees request leave and see their balance,
and a manager approves or rejects it. An AI Copilot drafts requests from plain language; only the employee
can send them.

## Demo

![Animated demo: AI agent drafts a request, the employee confirms, the manager approves](docs/demo/demo.gif)

Steps 1 to 5 show the AI agent at work: it reads and drafts, and the employee presses Confirm.

[Step-by-step walkthrough](docs/demo/README.md)

## Screens

**AI Copilot: a plain-language request becomes a draft, and nothing is sent until Confirm**

![Leave Copilot](docs/images/copilot.jpg)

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

## The Copilot

The model is given two tools: read the balance, and draft a request. It has no tool that writes, and it
cannot choose whose leave it sees. Confirm posts the draft to the same endpoint as the form, so every
rule runs again. Dates, working days and balances are calculated by the application.

Testing with the real model (`gpt-4o-mini`) showed why the code matters:

- It did weekday arithmetic wrong ("next Friday" became a Wednesday). The application now works the
  dates out and hands them to the model.
- It drafted a three-day request as three one-day drafts, so only the last day would have been sent.
  The draft tool now combines back-to-back days.

After those fixes, 10 sample phrasings gave the intended dates and type in 30 of 30 attempts. The
instructions were tuned against those same phrasings, so expect less on new wording, and read the draft
before confirming.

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

To use the Copilot, add your own OpenAI key. It is stored outside the repository:

```
dotnet user-secrets set "OpenAI:ApiKey" "<your key>" --project src/LeaveTracker.Api
```

Chat messages and the selected person's leave figures are sent to OpenAI. Without a key the rest of the
app works and the panel says it is not set up. The model is set by `OpenAI:Model` in `appsettings.json`.

## Test it

```
dotnet test LeaveTracker.slnx
npm test --prefix src/LeaveTracker.Web -- --watch=false
```

## How it was built

Each step produced a document that was reviewed before the next one started.

![AI-native SDLC flow: user stories, /init, constitution, specify, clarify, plan, tasks, analyze, implement](docs/images/skill-flow.png)

The dashed steps ran as commands in a first version of this project; their results were carried into this
build.

| Step | Output |
|---|---|
| User stories | [docs/](docs) |
| Project rules | [constitution](.specify/memory/constitution.md) |
| Specification | [spec.md](specs/001-team-leave-tracker/spec.md) |
| Technical plan and API contract | [plan.md](specs/001-team-leave-tracker/plan.md), [api.md](specs/001-team-leave-tracker/contracts/api.md) |
| Task list | [tasks.md](specs/001-team-leave-tracker/tasks.md) |
| Implementation | One commit per phase, business rules tested before they were written |

The Copilot went through the same steps, in [specs/002-ai-leave-copilot](specs/002-ai-leave-copilot).
Its tests use a scripted stand-in for the model, so they need no key.
