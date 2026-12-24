# Implementation Plan: AI Leave Copilot

**Branch**: `002-ai-leave-copilot` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

A chat panel on My leave. The model can read the selected employee's balance and prepare a draft.
It has no tool that writes. The panel shows the draft, and Confirm posts it to the existing
`POST /api/leave-requests`.

## Technical Context

**Language/Version**: C# on .NET 11; TypeScript with Angular 21
**Primary Dependencies**: Microsoft.Extensions.AI 11.1.0, Microsoft.Extensions.AI.OpenAI 11.1.0, OpenAI 2.15.0 (latest stable on NuGet on 2026-12-24)
**Storage**: none new; conversations and drafts are not saved
**Testing**: xUnit with a scripted chat client behind the real tool-calling pipeline; Vitest
**Constraints**: 30 second limit per reply; key from user-secrets or environment; no new UI libraries
**Scale/Scope**: one endpoint, two tools, one panel

## Constitution Check

| Principle | Result | How |
|---|---|---|
| I Fixed stack | Pass | Only the listed AI packages; no Markdown library |
| II Thin controllers | Pass | Tools call existing services |
| III Tests first | Pass | Guardrail and draft rules tested before code |
| IV ProblemDetails | Pass | New 503 kind, no internal details |
| V TimeProvider | Pass | "Today" and the time limit come from it |
| VI Safe AI actions | Pass | No write tool; employee id fixed by the server; figures computed by services |
| VII Simple POC | Pass | No agent framework, no saved state |
| Data and secrets | Pass | Key never in a committed file |

Re-checked after design: unchanged.

## Project Structure

```text
src/LeaveTracker.Api/
  Controllers/AgentController.cs
  Contracts/AgentDtos.cs
  Services/Copilot/    CopilotService, LeaveTools, CopilotOptions
src/LeaveTracker.Web/src/app/
  core/agent-api.service.ts
  my-leave/copilot/    panel, draft card, safe text formatting
tests/LeaveTracker.Tests/
  Unit/Copilot*  Integration/AgentApiTests.cs  TestSupport/ScriptedChatClient.cs
```

## Phases

1. Packages, settings and a draft check that saves nothing
2. Balance questions (user story 1)
3. Drafting (user story 2, API)
4. Chat panel with Confirm and Cancel
5. Live check with a real key, and polish
