# Functional flow

```
Employee                         API                                   SQLite
  |-- app loads ----------------> GET /api/employees
  |-- open "My leave" ----------> GET /api/employees/{id}/balance ---> read
  |                               GET /api/employees/{id}/leave-requests (newest first)
  |-- submit form --------------> POST /api/leave-requests
  |                                 validate dates, overlap, balance
  |                                 insert (Pending) ---------------> LeaveRequests
  |<-- 201 + request -------------|

Employee via AI Copilot
  |-- "I want next Fri off" ----> POST /api/agent/chat
  |                                 agent reads balance, drafts (nothing saved)
  |<-- reply + draft card --------|
  |-- press "Confirm" ----------> POST /api/leave-requests (same checks as the form)
  |                                 insert (Pending) ---------------> LeaveRequests
  |<-- 201 + request -------------|

Manager
  |-- open "Approvals" ---------> GET /api/managers/{id}/pending
  |-- approve ------------------> POST /api/leave-requests/{id}/approve  { managerId }
  |                                 check manager, status, balance
  |-- reject + comment ---------> POST /api/leave-requests/{id}/reject   { managerId, comment }
```
