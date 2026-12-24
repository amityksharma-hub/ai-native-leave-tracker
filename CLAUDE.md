# Team Leave Tracker (AI-native POC)

Employees request leave and see their balance; a manager approves or rejects; an AI Copilot does the
same requests by chat. Follow the constitution in .specify/memory/constitution.md.

Requirements: docs/ (user stories 1-3, functional flow, architecture). Feature specs: specs/.

## Layout
- src/LeaveTracker.Api   ASP.NET Core Web API (.NET 11), port 5080
- src/LeaveTracker.Web   Angular 21, port 4200, proxies /api to 5080
- tests/LeaveTracker.Tests  xUnit
- LeaveTracker.slnx

## AI Copilot
- Code: src/LeaveTracker.Api/Services/Copilot, panel in src/LeaveTracker.Web/src/app/my-leave/copilot.
- The model has no tool that writes; only the Confirm button submits. Keep it that way.
- The employee id is fixed by the server, never a tool argument.
- The OpenAI key lives in user-secrets, never in a committed file. Tests use ScriptedChatClient.

## Commands
- dotnet build LeaveTracker.slnx
- dotnet test LeaveTracker.slnx
- dotnet test LeaveTracker.slnx --filter "FullyQualifiedName~ApprovalServiceTests"
- dotnet run --project src/LeaveTracker.Api   (migrates and seeds in Development)
- dotnet tool run dotnet-ef migrations add <Name> -p src/LeaveTracker.Api -o Data/Migrations
- In src/LeaveTracker.Web: npm install, npm start, npx ng test --watch=false (Vitest), npx ng build
- .claude/launch.json starts both servers for the preview pane

## Rules that are easy to get wrong
- Balance shown = allowance minus Approved Annual days this year.
- Submit check also subtracts Pending; approval check subtracts Approved only.
- Each calendar year has its own allowance; a request cannot span two years.
- The manager does not request leave.
