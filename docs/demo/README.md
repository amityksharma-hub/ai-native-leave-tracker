# Demo

Recorded on 24 December 2026 from the running app with seeded demo data and the real model
(`gpt-4o-mini`). "Next Monday" in the chat is relative to that date.

![Animated demo](demo.gif)

## Steps 1 to 5: the AI agent

The Leave Copilot is an agent: the model decides which tool to call to answer. It has two, and neither
saves anything. In the demo, these steps are outlined in purple.

| # | Who | What happens | Screen |
|---|---|---|---|
| 1 | **AI agent** | The Copilot panel, ready for plain language | [view](01.jpg) |
| 2 | **AI agent** | Alice asks for her balance: tool `get_leave_balance` | [view](02.jpg) |
| 3 | **AI agent** | "I want next Monday and Tuesday off": tool `draft_leave_request`, nothing saved | [view](03.jpg) |
| 4 | **Alice** | She presses Confirm, which adds one Pending request | [view](04.jpg) |
| 5 | **AI agent** | The same days again: the draft is refused as an overlap and it explains | [view](05.jpg) |

## Steps 6 to 10: the manager and the result

| # | Who | What happens | Screen |
|---|---|---|---|
| 6 | Maria | Sees pending requests and a team warning | [view](06.jpg) |
| 7 | Maria | Rejecting Dana's request needs a comment | [view](07.jpg) |
| 8 | Maria | Dana is rejected and Alice approved, leaving Chen | [view](08.jpg) |
| 9 | Alice | Her request is Approved and her balance is 16 | [view](09.jpg) |
| 10 | Dana | Sees why the request was rejected | [view](10.jpg) |

## Try it yourself

Follow [Run it](../../README.md#run-it) in the main README. The model words its replies differently each
time.
