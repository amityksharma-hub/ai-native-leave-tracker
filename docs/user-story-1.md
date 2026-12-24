# User Story 1: Request leave

As an employee, I want to submit a leave request and see my remaining balance, so that I know whether I can take the days off.

## Acceptance criteria

- The employee picks a start date, an end date and a leave type (Annual or Sick), and can add a reason (max 200 characters).
- Working days are counted Monday to Friday only.
- The request is saved with status Pending.
- The form shows the remaining Annual balance (yearly allowance 18 days minus approved Annual days this year).
- Validation: end date not before start date; start date not in the past; no overlap with the employee's own Pending or Approved requests; an Annual request can't exceed the remaining balance; a request with zero working days (e.g. weekend only) is blocked.
- The employee sees a list of their requests with status, newest first.
- Balance rules: a new Annual request is checked against the allowance minus Approved and Pending Annual days in the request's own calendar year. Sick leave has no limit and never reduces the Annual balance. A request may not span two calendar years (blocked with a clear message).
