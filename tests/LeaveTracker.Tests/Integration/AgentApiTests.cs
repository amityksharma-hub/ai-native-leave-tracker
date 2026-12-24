using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Integration;

public class AgentApiTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory = new();
    private readonly HttpClient _client;
    private readonly int _alice;

    public AgentApiTests()
    {
        _client = _factory.CreateClient();
        var alice = 0;
        _factory.WithDb(db => alice = db.AddEmployee(db.AddManager(), "Alice").Id);
        _alice = alice;
    }

    private Task<HttpResponseMessage> Chat(string role = "user") => _client.PostAsJsonAsync("/api/agent/chat",
        new { employeeId = _alice, messages = new[] { new { role, content = "What is my balance?" } } });

    [Fact]
    public async Task Answers_a_balance_question()
    {
        _factory.Chat.CallTool("get_leave_balance").Say("You have **18** days.");

        var response = await Chat();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("""{"reply":"You have **18** days.","draft":null}""", await response.Content.ReadAsStringAsync());
        Assert.Contains("\"remaining\":18", Assert.Single(_factory.Chat.ToolResults));
    }

    [Fact]
    public async Task A_bad_role_is_a_400()
    {
        var response = await Chat("system");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Send a message to the Copilot.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task A_provider_failure_is_a_503_problem()
    {
        _factory.Chat.Fail(new HttpRequestException("401 bad key sk-secret"));

        var response = await Chat();
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("You can still use the form.", body);
        Assert.DoesNotContain("sk-secret", body);
    }

    [Fact]
    public async Task A_draft_is_saved_only_when_it_is_posted_as_a_request()
    {
        _factory.Chat
            .CallTool("draft_leave_request", new() { ["startDate"] = "2026-03-06", ["endDate"] = "2026-03-06" })
            .Say("Please confirm.");

        var reply = await (await Chat()).Content.ReadFromJsonAsync<JsonElement>();
        var draft = reply.GetProperty("draft");
        var saved = 0;
        _factory.WithDb(db => saved = db.LeaveRequests.Count());
        Assert.Equal(0, saved);

        // What the Confirm button sends.
        var confirm = await _client.PostAsJsonAsync("/api/leave-requests", new
        {
            employeeId = _alice,
            type = draft.GetProperty("type").GetString(),
            startDate = draft.GetProperty("startDate").GetString(),
            endDate = draft.GetProperty("endDate").GetString(),
        });

        Assert.Equal(HttpStatusCode.Created, confirm.StatusCode);
    }

    public void Dispose() => _factory.Dispose();
}
