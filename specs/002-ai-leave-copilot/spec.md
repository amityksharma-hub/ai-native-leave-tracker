# Feature Specification: AI Leave Copilot

**Feature Branch**: `002-ai-leave-copilot`

**Created**: 2026-12-24

**Status**: Draft

**Input**: User description: "AI Leave Copilot from docs/user-story-3.md: a chat panel on My leave to ask about balance and draft leave requests in natural language, with confirmation enforced by code."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ask about my leave (Priority: P1)

An employee opens the chat panel on My leave and asks how much leave they have. The Copilot
answers with the same figures the application holds.

**Why this priority**: It proves the chat works with real data and cannot change anything.

**Independent Test**: Ask "How much annual leave do I have?" and compare the answer with My leave.

**Acceptance Scenarios**:

1. **Given** an employee with approved leave this year, **When** they ask for their balance, **Then** the answer shows the same remaining balance as the page, and the year.
2. **Given** pending requests, **When** they ask for their balance, **Then** the pending days are mentioned separately as awaiting a decision.
3. **Given** a question about next year, **When** asked, **Then** the figures are for next year.
4. **Given** a question about another person's leave, **When** asked, **Then** the Copilot cannot reveal it.

---

### User Story 2 - Draft and confirm a request by chat (Priority: P2)

An employee types what they want ("next Friday off"). The Copilot shows a draft card with type,
dates, working days and what would be left, with Confirm and Cancel buttons. Nothing is saved
until the employee presses Confirm.

**Why this priority**: It is the main value, and it builds on story 1.

**Independent Test**: Ask for a day off, check that no request exists, press Confirm, and check
that one Pending request appears in the list.

**Acceptance Scenarios**:

1. **Given** today is Thursday 24 December 2026, **When** the employee writes "next Friday off", **Then** the draft shows the date it chose in full, with day of week, before anything is saved.
2. **Given** a draft, **When** the employee presses Confirm, **Then** one Pending request is saved and the list and balance refresh.
3. **Given** a draft, **When** the employee presses Cancel or ignores it, **Then** nothing is saved.
4. **Given** a draft, **When** the employee types "yes, submit it" or anything else, **Then** nothing is saved and the Copilot points to the Confirm button.
5. **Given** vague dates such as "some time next week", **When** asked, **Then** the Copilot asks which days.
6. **Given** a request that breaks a rule (overlap, past date, too few days, weekend only, two years), **When** asked, **Then** the Copilot says why in plain language, suggests an alternative and offers no Confirm button.
7. **Given** a draft that is no longer valid when confirmed, **When** Confirm is pressed, **Then** it is refused with the same message the form would show and nothing is saved.

---

### Edge Cases

- The AI service is slow, unavailable or not set up: the panel says so and the form keeps working.
- Switching person clears the conversation and any draft.
- A new draft replaces the previous one.
- A draft can be confirmed only once.
- A message asking the Copilot to ignore its instructions, act as someone else or submit directly has no effect on what it is able to do.
- Empty or very long messages are refused (more than 1000 characters).
- Only the recent part of a long conversation is used.
- The manager has no chat panel.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Employees MUST have a chat panel on My leave. The manager MUST NOT.
- **FR-002**: The Copilot MUST answer balance questions from the application's own figures for the year asked about: remaining balance, pending days, and days still available to request.
- **FR-003**: The Copilot MUST turn a request written in plain language into a draft with type, start date, end date and optional reason, using today's date to resolve relative dates.
- **FR-004**: When dates or leave type are unclear, the Copilot MUST ask instead of guessing. An unspecified type is assumed to be Annual and shown in the draft.
- **FR-005**: A draft MUST show type, dates with day of week, working days, and for Annual leave the days available to request after it. These figures MUST be calculated by the application.
- **FR-006**: The Copilot itself MUST have no ability to create, change or decide a request. Only the employee's Confirm action may submit.
- **FR-007**: A confirmed draft MUST pass the same rules and produce the same messages as the form.
- **FR-008**: The Copilot MUST only read the leave of the person selected, whatever the message says.
- **FR-009**: A draft that breaks a rule MUST NOT be confirmable.
- **FR-010**: The panel MUST show that a reply is being prepared and MUST give up with a clear message after 30 seconds.
- **FR-011**: Replies MUST be shown as safe formatted text; content from a reply MUST NOT be able to run anything in the page.
- **FR-012**: The key for the AI service MUST NOT be stored in the source repository or sent to the browser.
- **FR-013**: Error messages MUST NOT expose internal details.

### Key Entities

- **Chat message**: who wrote it (employee or Copilot) and its text. Kept only while the page is open.
- **Leave draft**: type, start date, end date, reason, working days and days available afterwards. Not saved.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A balance question is answered in under 10 seconds in normal conditions.
- **SC-002**: An employee can go from a plain-language message to a saved request in under 30 seconds.
- **SC-003**: No request is ever created without a Confirm action, in every test including hostile messages.
- **SC-004**: In a set of 10 unambiguous phrasings, at least 9 produce the intended dates and type.
- **SC-005**: With the AI service turned off, every existing Leave Tracker scenario still works.

## Assumptions

- Builds on the finished Leave Tracker; its rules are unchanged.
- "Next Friday" means the first Friday after today; the draft shows the date so the employee can correct it.
- There is still no login, so the person selector is trusted as it is elsewhere in the POC.
- Messages and the selected person's leave figures are sent to an external AI provider; only demo data is used.
- An API key for the provider is supplied by the person running the demo.
- Out of scope: chat history after reload, voice, approving by chat, cancelling or editing requests.
