# API Contract

JSON, camelCase, enums as strings, dates as `yyyy-MM-dd`. Base URL http://localhost:5080.

## Shared types
```ts
type LeaveType = 'Annual' | 'Sick';
type LeaveStatus = 'Pending' | 'Approved' | 'Rejected';
interface Employee { id: number; name: string; managerId: number | null; isManager: boolean; }
interface Balance { employeeId: number; year: number; allowance: number; approvedDays: number; remaining: number; }
interface LeaveRequest {
  id: number; employeeId: number; employeeName: string; startDate: string; endDate: string;
  type: LeaveType; reason: string | null; workingDays: number; status: LeaveStatus;
  managerComment: string | null; createdAt: string; decidedAt: string | null;
}
interface PendingRequest extends LeaveRequest { remainingBalance: number; teamMembersOff: number; }
```

## Endpoints
| Method and path | Body | Success |
|---|---|---|
| GET /api/employees | - | 200 Employee[] ordered by name |
| GET /api/employees/{id}/balance | - | 200 Balance (current year) |
| GET /api/employees/{id}/leave-requests | - | 200 LeaveRequest[] newest first |
| POST /api/leave-requests | employeeId, startDate, endDate, type, reason? | 201 LeaveRequest |
| GET /api/managers/{id}/pending | - | 200 PendingRequest[] oldest first |
| POST /api/leave-requests/{id}/approve | managerId | 200 LeaveRequest |
| POST /api/leave-requests/{id}/reject | managerId, comment | 200 LeaveRequest |

## Errors (ProblemDetails)
400 validation (`errors[field][]`), 403, 404, 409 with `detail`; 500 "An unexpected error occurred."

| Case | Status, key | Message |
|---|---|---|
| Unknown employee / manager submits | 400 employeeId | Choose an employee who can request leave. |
| End before start | 400 endDate | End date cannot be before the start date. |
| Start in the past | 400 startDate | Leave cannot start in the past. |
| Two years | 400 dates | A request cannot span two calendar years. |
| No working days | 400 dates | The selected dates contain no working days. |
| Reason too long | 400 reason | Reason must be 200 characters or fewer. |
| Overlap | 400 dates | These dates overlap one of your pending or approved requests. |
| Balance at submit | 400 type | Not enough Annual leave: {n} days available. |
| Missing field | 400 field | {field} is required. |
| Unknown request | 404 | Leave request not found. |
| Wrong manager | 403 | Only this employee's manager can decide this request. |
| Already decided | 409 | This request has already been decided. |
| Balance at approval | 409 | Not enough Annual leave to approve: {n} days remaining. |
| Comment missing | 400 comment | A comment is required to reject a request. |
| Comment too long | 400 comment | Comment must be 200 characters or fewer. |
