# User Story 2: Approve or reject leave

As a manager, I want to see pending requests from my team and approve or reject them, so that leave is decided quickly and fairly.

## Acceptance criteria

- The manager sees all Pending requests from their direct reports, oldest first, with the employee's remaining balance (for the request's year) next to each.
- Approve: status becomes Approved and the balance drops. The balance is re-checked at approval time (against Approved days only); if it is no longer enough, approval is blocked with a clear message and the request stays Pending.
- The acting manager is sent as managerId; the API rejects the call if that person is not the employee's manager.
- Reject: a comment is required (max 200 characters); status becomes Rejected.
- Warning (not a block): if other team members already have Approved leave overlapping those dates, show "N team members already off on these dates" ("1 team member ..." when N is 1). "Team" means people with the same manager.
- The manager is in the person selector but sees only Approvals, has no My leave page and does not request leave.
- A request that is no longer Pending can't be approved or rejected again.
