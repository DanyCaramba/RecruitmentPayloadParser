using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RecruitmentPayloadParser.Tests.Helpers;

namespace RecruitmentPayloadParser.Tests.Integration;

public class ParseControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private const string Endpoint = "/api/v1/parse-content";

    public ParseControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private static StringContent CreateJsonPayload(object payload)
    {
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static async Task<JsonElement> ParseResponseBody(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        return JsonDocument.Parse(body).RootElement;
    }

    [Fact]
    public async Task ParseContent_ShouldReturn200Ok_WhenPayloadIsValidCsv()
    {
        var payload = new { type = "CSV", content = TestHelpers.ToBase64("Name,Age\nAlice,30") };

        var response = await _client.PostAsync(Endpoint, CreateJsonPayload(payload));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await ParseResponseBody(response);
        body.GetProperty("success").GetBoolean().Should().BeTrue();
        body.GetProperty("processedCount").GetInt32().Should().BeGreaterThan(0);
        body.GetProperty("parsedData").ValueKind.Should().Be(JsonValueKind.Array);
    }

    [Fact]
    public async Task ParseContent_ShouldReturn200Ok_WhenPayloadIsValidJson()
    {
        var payload = new { type = "INTERNAL_JSON", content = TestHelpers.ToBase64("""{"key":"value"}""") };

        var response = await _client.PostAsync(Endpoint, CreateJsonPayload(payload));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await ParseResponseBody(response);
        body.GetProperty("success").GetBoolean().Should().BeTrue();
        body.GetProperty("processedCount").GetInt32().Should().Be(1);
    }

    [Fact]
    public async Task ParseContent_ShouldReturn400BadRequest_WhenBase64IsInvalid()
    {
        var payload = new { type = "CSV", content = "!!!invalid-base64!!!" };

        var response = await _client.PostAsync(Endpoint, CreateJsonPayload(payload));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await ParseResponseBody(response);
        body.GetProperty("error").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("status").GetInt32().Should().Be(400);
    }

    [Fact]
    public async Task ParseContent_ShouldReturn400BadRequest_WhenContentTypeIsUnsupported()
    {
        var content = new StringContent("""{"type": 999, "content": "dGVzdA=="}""", Encoding.UTF8, "application/json");

        var response = await _client.PostAsync(Endpoint, content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ParseContent_ShouldReturn422UnprocessableEntity_WhenParsingFails()
    {
        var payload = new { type = "INTERNAL_JSON", content = TestHelpers.ToBase64("{not valid json at all}") };

        var response = await _client.PostAsync(Endpoint, CreateJsonPayload(payload));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await ParseResponseBody(response);
        body.GetProperty("error").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("status").GetInt32().Should().Be(422);
    }

    [Fact]
    public async Task ParseContent_ShouldReturnErrorFormat_WhenRequestFails()
    {
        var payload = new { type = "CSV", content = "!!!bad-base64!!!" };

        var response = await _client.PostAsync(Endpoint, CreateJsonPayload(payload));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await ParseResponseBody(response);

        body.TryGetProperty("error", out var errorProp).Should().BeTrue();
        body.TryGetProperty("status", out var statusProp).Should().BeTrue();
        body.TryGetProperty("timestamp", out var timestampProp).Should().BeTrue();

        errorProp.GetString().Should().NotBeNullOrWhiteSpace();
        statusProp.GetInt32().Should().Be(400);
        timestampProp.GetString().Should().NotBeNullOrWhiteSpace();
        DateTime.TryParse(timestampProp.GetString(), out _).Should().BeTrue();
    }
}
