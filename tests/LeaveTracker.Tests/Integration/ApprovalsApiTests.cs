using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Integration;

public class ApprovalsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly int _managerId;
    private readonly int _aliceId;
    private readonly int _requestId;

    public ApprovalsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        factory.Reset();
        int managerId = 0, aliceId = 0, requestId = 0;
        factory.WithDb(db =>
        {
            var manager = db.AddManager();
            var alice = db.AddEmployee(manager, "Alice");
            managerId = manager.Id;
            aliceId = alice.Id;
            requestId = db.AddRequest(alice, new DateOnly(2026, 4, 6), new DateOnly(2026, 4, 7), 2).Id;
        });
        (_managerId, _aliceId, _requestId) = (managerId, aliceId, requestId);
    }

    private Task<HttpResponseMessage> Decide(string action, object body, int? id = null) =>
        _client.PostAsJsonAsync($"/api/leave-requests/{id ?? _requestId}/{action}", body);

    private static async Task<JsonElement> Json(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

    private static void AssertProblem(HttpStatusCode status, HttpResponseMessage response)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Lists_pending_requests()
    {
        var row = (await Json(await _client.GetAsync($"/api/managers/{_managerId}/pending")))[0];

        Assert.Equal("Alice", row.GetProperty("employeeName").GetString());
        Assert.Equal(18, row.GetProperty("remainingBalance").GetInt32());
        Assert.Equal(0, row.GetProperty("teamMembersOff").GetInt32());
        Assert.Equal("Pending", row.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Approves_once_then_conflicts()
    {
        var first = await Decide("approve", new { managerId = _managerId });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("Approved", (await Json(first)).GetProperty("status").GetString());
        AssertProblem(HttpStatusCode.Conflict, await Decide("approve", new { managerId = _managerId }));
    }

    [Fact]
    public async Task Refuses_a_wrong_manager_and_an_unknown_request()
    {
        AssertProblem(HttpStatusCode.Forbidden, await Decide("approve", new { managerId = _aliceId }));
        AssertProblem(HttpStatusCode.NotFound, await Decide("approve", new { managerId = _managerId }, id: 999));
    }

    [Theory]
    [InlineData("approve")]
    [InlineData("reject")]
    public async Task A_missing_managerId_is_400(string action)
    {
        var response = await Decide(action, new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await Json(response)).GetProperty("errors").TryGetProperty("managerId", out _));
    }

    [Fact]
    public async Task Rejects_only_with_a_comment()
    {
        var refused = await Decide("reject", new { managerId = _managerId });

        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.True((await Json(refused)).GetProperty("errors").TryGetProperty("comment", out _));

        var rejected = await Decide("reject", new { managerId = _managerId, comment = "Release week" });
        Assert.Equal("Release week", (await Json(rejected)).GetProperty("managerComment").GetString());
    }
}
