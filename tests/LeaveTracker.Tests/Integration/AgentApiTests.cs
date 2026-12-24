using System.Net;
using System.Net.Http.Json;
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

    public void Dispose() => _factory.Dispose();
}
