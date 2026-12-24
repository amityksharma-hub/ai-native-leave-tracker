# Data Model

Nothing is saved.

## ChatMessage
| Field | Rules |
|---|---|
| role | `user` or `assistant` |
| content | required; a `user` message is at most 1000 characters; older assistant text is cut to 4000 |

## LeaveDraft
| Field | Rules |
|---|---|
| type | Annual or Sick |
| startDate, endDate | pass every submit rule |
| reason | optional, max 200 |
| workingDays | from the application |
| availableAfter | Annual only: allowance - Approved - Pending - workingDays for that year; otherwise null |

A turn returns at most one draft. Back-to-back days of one type, drafted separately, are combined;
other separate leave keeps the first draft and says so. A later failed attempt removes it.

## Tools
| Tool | Arguments | Result |
|---|---|---|
| get_leave_balance | year (optional) | year, allowance, approved, remaining, pending, available |
| draft_leave_request | type, startDate, endDate, reason? | the draft, or the rule messages |
