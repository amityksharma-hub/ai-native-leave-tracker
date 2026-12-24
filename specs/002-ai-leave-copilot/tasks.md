# Tasks: AI Leave Copilot

Tests come before code and are seen to fail (constitution III).
API = `src/LeaveTracker.Api`, Tests = `tests/LeaveTracker.Tests`, UI = `src/LeaveTracker.Web/src/app`.

## Phase 1: Setup and draft check

- [X] T001 Add the AI packages from plan.md to API/LeaveTracker.Api.csproj
- [X] T002 Enable user-secrets for API/LeaveTracker.Api.csproj; add OpenAI:Model to API/appsettings.json (no key)
- [X] T003 Tests for checking a request without saving in Tests/Unit/LeaveCheckTests.cs
- [X] T004 CheckAsync in API/Services/LeaveRequestService.cs (data-model.md `LeaveDraft.workingDays`, `LeaveDraft.availableAfter`, `LeaveDraft.startDate`, `LeaveDraft.endDate`, `LeaveDraft.type`, `LeaveDraft.reason`)

## Phase 2: Balance questions (US1)

**Independent test**: a balance question returns the same figures as the page.

- [X] T005 [US1] Scripted chat client in Tests/TestSupport/ScriptedChatClient.cs
- [X] T006 [US1] Tests for the balance tool and chat endpoint in Tests/Unit/CopilotServiceTests.cs and Tests/Integration/AgentApiTests.cs
- [X] T007 [US1] Balance tool in API/Services/Copilot/LeaveTools.cs
- [X] T008 [US1] CopilotService in API/Services/Copilot (data-model.md `ChatMessage.role`, `ChatMessage.content`; 20-message history, 30 second limit)
- [X] T009 [US1] AgentController, 503 errors and chat client registration in API

## Phase 3: Drafting (US2, API)

**Independent test**: a draft is returned and no request is saved.

- [X] T010 [US2] Tests for drafts, refusals and hostile messages in Tests/Unit/CopilotDraftTests.cs
- [X] T011 [US2] Draft tool in API/Services/Copilot/LeaveTools.cs and draft in the response

## Phase 4: Chat panel (US1, US2)

**Independent test**: ask, see a draft, Confirm, and one Pending row appears.

- [X] T012 [US1] Specs for the API service, safe formatting and panel in UI/core and UI/my-leave/copilot
- [X] T013 [US1] UI/core/agent-api.service.ts
- [X] T014 [US2] Panel with draft card, Confirm and Cancel in UI/my-leave/copilot
- [X] T015 [US2] Add the panel to UI/my-leave and reload after Confirm; browser check

## Phase 5: Live check and polish

- [X] T016 Run the live checks in quickstart.md with a real key
- [X] T017 Update README.md and CLAUDE.md
- [X] T018 Run all tests and builds

Phases run in order.
