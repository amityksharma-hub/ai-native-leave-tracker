# User Story 3: AI Leave Copilot

As an employee, I want to request leave and ask about my balance using a natural-language chat, so that I don't have to calculate dates, check balances or fill out forms by hand.

## Acceptance criteria

- A chat panel is added to the My leave page.
- The employee can type natural-language messages (e.g. "I want to take next Friday off"). Vague dates such as "next week" lead to a follow-up question.
- Before anything is submitted, the Copilot shows a draft with leave type, start and end dates, working days and days left, with Confirm and Cancel buttons. Typing "yes" does not submit.
- Confirmation is enforced by the server code, not only by the model's instructions.
- The server fixes the employee identity; the model cannot choose whose leave it reads or creates.
- Balances are for the calendar year of the requested leave. Working days are calculated by the application, not the model.
- Rule failures (balance, overlap, past date) are explained in plain language with a suggested alternative.
- If the AI service is slow or unavailable, the user gets a clear message and the form still works.
- On successful submission the page refreshes the balance and list.
- Uses Microsoft.Extensions.AI and an OpenAI model. The API key is never committed.
