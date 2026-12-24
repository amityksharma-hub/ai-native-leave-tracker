# Agent API

## POST /api/agent/chat
Request
```json
{ "employeeId": 2, "messages": [ { "role": "user", "content": "next Friday off" } ] }
```
The last message must be from `user`.

200
```json
{ "reply": "Here is a draft...",
  "draft": { "type": "Annual", "startDate": "2027-01-01", "endDate": "2027-01-01",
             "reason": null, "workingDays": 1, "availableAfter": 17 } }
```
`draft` is null when there is nothing to confirm.

| Case | Status | Message |
|---|---|---|
| Unknown employee or manager | 400 employeeId | Choose an employee who can request leave. |
| No messages, bad role, last not from user, empty | 400 messages | Send a message to the Copilot. |
| Too long | 400 messages | Messages must be 1000 characters or fewer. |
| No key configured | 503 | The Copilot is not set up. You can still use the form. |
| Timeout or provider error | 503 | The Copilot is unavailable right now. You can still use the form. |

## Confirm
The panel posts the draft, with `employeeId`, to `POST /api/leave-requests`. No new endpoint.
