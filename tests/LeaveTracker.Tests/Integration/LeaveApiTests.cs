using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Integration;

public class LeaveApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly int _aliceId;

    public LeaveApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        factory.Reset();
        var aliceId = 0;
        factory.WithDb(db => aliceId = db.AddEmployee(db.AddManager(), "Alice").Id);
        _aliceId = aliceId;
    }

    private object Request(string start = "2026-03-09", string end = "2026-03-10") =>
        new { employeeId = _aliceId, startDate = start, endDate = end, type = "Annual", reason = "Trip" };

    private static async Task<JsonElement> Json(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

    [Fact]
    public async Task Lists_employees()
    {
        var people = await Json(await _client.GetAsync("/api/employees"));

        Assert.Equal("Alice", people[0].GetProperty("name").GetString());
        Assert.False(people[0].GetProperty("isManager").GetBoolean());
        Assert.True(people[1].GetProperty("isManager").GetBoolean());
    }

    [Fact]
    public async Task Submits_a_request_then_lists_it_and_keeps_the_balance()
    {
        var created = await _client.PostAsJsonAsync("/api/leave-requests", Request());

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var body = await Json(created);
        Assert.Equal("Pending", body.GetProperty("status").GetString());
        Assert.Equal("2026-03-09", body.GetProperty("startDate").GetString());

        var list = await Json(await _client.GetAsync($"/api/employees/{_aliceId}/leave-requests"));
        Assert.Equal("Annual", list[0].GetProperty("type").GetString());
        Assert.EndsWith("Z", list[0].GetProperty("createdAt").GetString());

        var balance = await Json(await _client.GetAsync($"/api/employees/{_aliceId}/balance"));
        Assert.Equal(18, balance.GetProperty("remaining").GetInt32());
    }

    [Fact]
    public async Task A_broken_rule_is_a_400_with_the_field_and_message()
    {
        var response = await _client.PostAsJsonAsync("/api/leave-requests", Request("2026-03-14", "2026-03-15"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await Json(response)).GetProperty("errors");
        Assert.Equal("The selected dates contain no working days.", errors.GetProperty("dates")[0].GetString());
    }

    [Fact]
    public async Task Missing_fields_are_400()
    {
        var response = await _client.PostAsJsonAsync("/api/leave-requests", new { employeeId = _aliceId });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await Json(response)).GetProperty("errors");
        Assert.Equal("startDate is required.", errors.GetProperty("startDate")[0].GetString());
        Assert.Equal("type is required.", errors.GetProperty("type")[0].GetString());
    }

    [Theory]
    [InlineData("""{"employeeId":1,"startDate":"next friday","endDate":"2026-03-10","type":"Annual"}""")]
    [InlineData("""{"employeeId":1,"startDate":"2026-03-09","endDate":"2026-03-10","type":7}""")]
    public async Task Unreadable_values_are_400_without_internal_type_names(string json)
    {
        var response = await _client.PostAsync("/api/leave-requests",
            new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.DoesNotContain("System.", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("balance")]
    [InlineData("leave-requests")]
    public async Task An_unknown_employee_is_404(string resource)
    {
        var response = await _client.GetAsync($"/api/employees/999/{resource}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Employee not found.", (await Json(response)).GetProperty("detail").GetString());
    }
}
