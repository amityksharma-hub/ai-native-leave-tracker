# Research and Decisions

| # | Decision | Rationale | Alternative rejected |
|---|---|---|---|
| R1 | Controllers, one API project | Small, familiar, easy to show | Minimal APIs; separate class libraries |
| R2 | Services behind interfaces | Testable and reusable as Copilot tools | Logic in controllers |
| R3 | Submission validation in two stages: field and date shape first, then overlap and balance | Overlap and balance are meaningless for invalid dates | One pass |
| R4 | Hand-written FixedTimeProvider; "today" from `GetLocalNow()` | Matches the local-date assumption; no extra package | UtcNow |
| R5 | Timestamps stored as UTC DateTime; leave dates as DateOnly | SQLite cannot order DateTimeOffset well | DateTimeOffset |
| R6 | Concurrency token on Status | The second simultaneous decision gets 409 | Locks |
| R7 | Overlap compares calendar ranges, including weekends | Simple and predictable | Working days only |
| R8 | A submit for the same employee is serialised in one process | Stops two quick submits passing the overlap check together | Ignore the race |
| R9 | Angular proxy to the API on 5080 | No CORS code | CORS policy |
| R10 | Angular scaffolded with `npx @angular/cli@21`; signals; no state library | Global CLI is v16 | Upgrading the global CLI |
| R11 | Manager = anyone with direct reports | No role column needed | Roles table |
| R12 | Seed all demo requests inside one calendar year; if within 3 weeks of 31 Dec, use next year | Cross-year requests are forbidden | Fixed dates |
