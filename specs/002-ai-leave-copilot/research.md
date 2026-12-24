# Research and Decisions

| # | Decision | Rationale | Alternative rejected |
|---|---|---|---|
| R1 | No submit tool; Confirm uses the existing submit endpoint | The guardrail holds whatever the model does, and all rules run again | A submit tool guarded by the prompt, or by reading "yes" |
| R2 | Tools are built per request with the employee id inside | The model has no id to choose | Id as a tool parameter |
| R3 | `ILeaveRequestService.CheckAsync` runs the submit rules without saving | Drafts and submits can never disagree | Re-implementing rules in the tool |
| R4 | Rule failures are returned to the model as tool results | It can explain and suggest | Letting the exception escape |
| R5 | `IChatClient` with function invocation, at most 5 rounds | Stops loops | Hand-written tool loop; agent framework |
| R6 | Model name from `OpenAI:Model`, default `gpt-4o-mini` | Cheap, and changeable without code | Hard-coded |
| R7 | No key, timeout or provider error gives 503 with a clear message | The form keeps working | Failing at startup |
| R8 | Client keeps history and sends it; server uses the last 20 messages | No server state | Stored conversations |
| R9 | The panel formats only bullets and bold, as text nodes | Model output can never become HTML | A Markdown library with innerHTML |
| R10 | Package API names are checked against the installed version when implementing | Versions move quickly | Copying sample code |
