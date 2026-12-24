# Data Model

## Employee
| Field | Type | Rules |
|---|---|---|
| Id | int | key |
| Name | string | required, max 100 |
| ManagerId | int? | self reference, restrict delete |
| AnnualAllowance | int | default 18 |

## LeaveRequest
| Field | Type | Rules |
|---|---|---|
| Id | int | key |
| EmployeeId | int | required |
| StartDate, EndDate | DateOnly | required |
| Type | Annual, Sick | stored as string |
| Reason | string? | max 200 |
| WorkingDays | int | computed by the service |
| Status | Pending, Approved, Rejected | stored as string; concurrency token |
| ManagerComment | string? | max 200 |
| CreatedAt | DateTime (UTC) | from TimeProvider |
| DecidedAt | DateTime? (UTC) | set on decision |

Index on (EmployeeId, Status).

## Derived values
- **Working days**: count of Monday to Friday from StartDate to EndDate inclusive.
- **Approved / Pending days (year)**: sum of WorkingDays of Annual requests in that status whose StartDate is in the year.
- **Remaining balance (year)**: AnnualAllowance - Approved.
- **Available to request (year)**: AnnualAllowance - Approved - Pending.
- **Team members off**: distinct other employees with the same manager who have an Approved request overlapping the range.

## Submission validation
Stage 1 (all errors returned together):
1. Employee exists and is not a manager (`employeeId`)
2. End date not before start (`endDate`)
3. Start date not before today (`startDate`)
4. Same calendar year (`dates`)
5. At least one working day (`dates`)
6. Reason max 200 (`reason`)

Stage 2 (only if stage 1 passes):
7. No overlap with own Pending or Approved (`dates`)
8. Annual only: working days <= available to request (`type`)

## State transitions
Pending -> Approved, or Pending -> Rejected. Both are final. Guard order: exists (404), acting
person is the manager (403), still Pending (409), then balance (409) or comment (400).

## Seed data
Maria Manager; Alice, Bob, Chen, Dana report to Maria. Let M be next Monday (next year's first
Monday if M + 22 days would cross into another year).

| Employee | Range | Type | Status |
|---|---|---|---|
| Alice | M to M+4 | Annual | Approved |
| Bob | M+1 to M+2 | Annual | Approved |
| Bob | M+14 to M+15 | Annual | Rejected, comment "Release week" |
| Chen | M to M+3 | Annual | Pending |
| Dana | M+21 to M+22 | Annual | Pending |
