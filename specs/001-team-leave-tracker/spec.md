# Feature Specification: Team Leave Tracker

**Feature Branch**: `001-team-leave-tracker`

**Created**: 2026-12-24

**Status**: Draft

**Input**: User description: "Build the Team Leave Tracker described in docs/user-story-1.md and docs/user-story-2.md. POC-sized: no login, email, holidays or half days. The AI Copilot is a separate later feature."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Request leave and see my balance (Priority: P1)

An employee picks who they are from a person selector, opens "My leave" and sees how many Annual
leave days they have left this year. They enter a start date, an end date, a type (Annual or Sick)
and an optional reason, then submit. The request is saved as Pending and appears at the top of
their list. If it breaks a rule, they get a clear message saying why.

**Why this priority**: There is nothing to decide until employees can request leave. On its own it
already lets the team record leave and lets each person know where they stand.

**Independent Test**: Select an employee, submit valid and invalid requests, and check the list,
status and balance. No manager action is needed.

**Acceptance Scenarios**:

1. **Given** 18 allowance days and no approved Annual leave this year, **When** the employee opens My leave, **Then** the balance shows 18.
2. **Given** today is a Monday, **When** they request Annual leave for next Monday to Friday, **Then** it is saved as Pending with 5 working days, first in the list.
3. **Given** a request from a Friday to the following Monday, **When** submitted, **Then** it counts 2 working days.
4. **Given** a request covering only Saturday and Sunday, **When** submitted, **Then** it is refused because it contains no working days.
5. **Given** an end date before the start date, **When** submitted, **Then** it is refused.
6. **Given** a start date before today, **When** submitted, **Then** it is refused because leave cannot start in the past.
7. **Given** an existing Pending or Approved request covering any chosen date, **When** submitted, **Then** it is refused because of the overlap.
8. **Given** 10 Approved and 5 Pending Annual days this year, **When** they request 4 Annual days, **Then** it is refused because only 3 are available.
9. **Given** the same employee, **When** they request 10 days of Sick leave, **Then** it is accepted and the Annual balance does not change.
10. **Given** a request from 29 December to 2 January, **When** submitted, **Then** it is refused because a request cannot span two calendar years.
11. **Given** a reason longer than 200 characters, **When** submitted, **Then** it is refused.
12. **Given** several requests, **When** the employee views My leave, **Then** all are listed newest first with status, and Rejected ones show the manager's comment.

---

### User Story 2 - Approve or reject my team's requests (Priority: P2)

A manager picks themselves in the person selector and sees "Approvals": every Pending request from
their direct reports, oldest first, each with the employee's remaining Annual balance and, if
relevant, how many other team members are already off. They approve, or reject with a comment.

**Why this priority**: It completes the leave lifecycle but depends on requests existing.

**Independent Test**: With seeded Pending requests, approve one and reject one as the manager and
check the statuses and balance.

**Acceptance Scenarios**:

1. **Given** three Pending requests from direct reports, **When** the manager opens Approvals, **Then** all three are listed oldest first with each balance.
2. **Given** a Pending 3-day Annual request and a balance of 10, **When** approved, **Then** it is Approved and the balance becomes 7.
3. **Given** a Pending 5-day Annual request and 15 of 18 days already Approved, **When** the manager approves, **Then** approval is blocked with a clear message and it stays Pending.
4. **Given** a Pending request, **When** rejected with a comment, **Then** it is Rejected and the employee sees the comment.
5. **Given** a Pending request, **When** rejected without a comment or with more than 200 characters, **Then** the rejection is refused.
6. **Given** two teammates with Approved leave overlapping the dates, **When** the manager views the request, **Then** it shows "2 team members already off on these dates" and can still be approved.
7. **Given** an already decided request, **When** someone tries to decide it again, **Then** it is refused.
8. **Given** a person who is not the employee's manager, **When** they try to decide the request, **Then** it is refused.

---

### Edge Cases

- A request starting today is allowed.
- A single weekday counts as 1 working day.
- A request starting the day after another ends is allowed; sharing even one date is refused.
- Rejected requests never block new ones or count toward the balance.
- An Annual request using exactly the available days is allowed, leaving 0.
- The team warning counts each teammate once, excludes the requester and Pending leave, and is hidden when 0.
- A Pending request can still be decided after its start date has passed.
- A request in next year is checked against next year's allowance.
- Approvals with nothing pending shows an empty-state message.
- If two decisions arrive for one request, only the first succeeds.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Users MUST be able to choose who they are acting as from a list of everyone. Employees see My leave; the manager sees only Approvals and does not request leave.
- **FR-002**: The system MUST NOT require sign-in or account creation.
- **FR-003**: Employees MUST be able to submit a request with start date, end date, type (Annual or Sick) and an optional reason of up to 200 characters.
- **FR-004**: Working days MUST be Monday to Friday only, both dates inclusive, whole days only.
- **FR-005**: Every accepted request MUST be saved as Pending with its working day count and submission time.
- **FR-006**: The system MUST refuse, with a clear message, a request where the end is before the start, the start is before today, there are no working days, it spans two calendar years, it overlaps the employee's own Pending or Approved requests, the reason is too long, or an Annual request exceeds the available balance.
- **FR-007**: The balance shown MUST be the allowance (18 by default) minus Approved Annual days in the current calendar year. No other balance figure is shown.
- **FR-008**: At submission, an Annual request MUST be checked against the allowance minus Approved and Pending Annual days in the request's own calendar year.
- **FR-009**: Sick leave MUST have no limit and never reduce the Annual balance.
- **FR-010**: Employees MUST see all their requests newest first, with dates, type, working days, reason, status and any rejection comment.
- **FR-011**: A manager MUST see direct reports' Pending requests oldest first, with name, dates, type, working days, reason and the remaining balance (allowance minus Approved Annual days) for the request's own year.
- **FR-012**: Each Pending request MUST show how many teammates (same manager) have overlapping Approved leave, as "N team members already off on these dates" ("1 team member..." for one). Count only; it never blocks.
- **FR-013**: A manager MUST be able to approve a Pending request; status and decision time are recorded.
- **FR-014**: At approval, an Annual request MUST be re-checked against the allowance minus Approved Annual days only. If it no longer fits, approval is blocked and it stays Pending.
- **FR-015**: A manager MUST be able to reject a Pending request with a comment of 1 to 200 characters.
- **FR-016**: Decisions by anyone other than the employee's manager MUST be refused.
- **FR-017**: Decisions on a request that is no longer Pending MUST be refused.
- **FR-018**: Every action MUST be validated by the system itself, not only the screen, and messages MUST NOT expose internal details.
- **FR-019**: The system MUST start with demo data: one manager, four employees reporting to them, and a few requests in different statuses.

### Key Entities

- **Employee**: a name, an optional manager, and a yearly Annual allowance (18 by default).
- **Leave Request**: one employee's request with start and end date, type, optional reason, working day count, status (Pending, Approved, Rejected), optional manager comment, submitted time and decided time.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An employee can submit a valid request in under 1 minute.
- **SC-002**: A manager can decide a pending request in under 30 seconds.
- **SC-003**: All acceptance scenarios in this spec pass.
- **SC-004**: Every refused action says which rule was broken.
- **SC-005**: The balance shown always equals the allowance minus Approved Annual days this year.
- **SC-006**: The team warning count matches the real number of overlapping teammates in every tested case.

## Assumptions

- One team, one manager, 18 days each; no carry-over, accrual or pro-rating.
- Out of scope: login and permissions beyond the manager check, notifications, public holidays, half days, cancelling or editing requests, other leave types, deployment, and the AI Copilot (separate feature).
- Approving takes no comment.
- "Today" is the local date where the system runs.
- Decisions are final.
