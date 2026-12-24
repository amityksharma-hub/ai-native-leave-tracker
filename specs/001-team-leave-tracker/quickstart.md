# Quickstart

## Build and test
```
dotnet build LeaveTracker.slnx
dotnet test LeaveTracker.slnx
```

## Run
```
dotnet run --project src/LeaveTracker.Api      # http://localhost:5080, migrates and seeds
cd src/LeaveTracker.Web ; npm install ; npx ng serve    # http://localhost:4200
```
Reset data: stop the API and delete `src/LeaveTracker.Api/leavetracker.db*`.

## Manual checks
The seed year Y is next year when today is within about 3 weeks of 31 Dec. My leave shows the
current year, so it then shows 18; Approvals shows year-Y balances.

1. Selector lists Maria Manager, Alice, Bob, Chen, Dana.
2. Alice sees her balance and her Approved request.
3. A weekend-only request is refused.
4. A past start date is refused.
5. An overlapping request is refused.
6. A 14-day request in year Y is refused (13 available).
7. A valid 2-day request appears first as Pending.
8. Maria sees pending requests oldest first; Chen's shows "2 team members already off on these dates".
9. Approve Chen's; it leaves the list and shows Approved for Chen.
10. Reject Dana's without a comment (refused), then with one.
