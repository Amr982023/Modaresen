using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Modaresen.UnitTests;

[Collection("Api")]
public class ApiEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ApiEndpointTests(ApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_endpoint_reports_ok()
    {
        var response = await _client.GetAsync("/health");
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("ok", body);
    }

    [Fact]
    public async Task Search_returns_seeded_teachers_with_prices()
    {
        var response = await _client.GetAsync("/api/teachers?pageSize=50");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var items = json.GetProperty("items");
        var total = json.GetProperty("total").GetInt32();

        Assert.True(total >= 10, $"expected the seeded teachers, got {total}");
        Assert.True(items.GetArrayLength() > 0);
        Assert.True(items[0].GetProperty("pricePerHour").GetDecimal() > 0);
        Assert.False(string.IsNullOrWhiteSpace(items[0].GetProperty("subjectName").GetString()));
    }

    [Fact]
    public async Task Subject_filter_narrows_the_result_to_math_teachers()
    {
        var response = await _client.GetAsync("/api/teachers?subject=1&pageSize=50");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var items = json.GetProperty("items");
        Assert.True(items.GetArrayLength() > 0);

        foreach (var item in items.EnumerateArray())
        {
            Assert.Equal(1, item.GetProperty("subjectId").GetInt32());
        }
    }

    [Fact]
    public async Task Price_ceiling_excludes_expensive_combinations()
    {
        var response = await _client.GetAsync("/api/teachers?maxPrice=140&pageSize=50");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        foreach (var item in json.GetProperty("items").EnumerateArray())
        {
            Assert.True(item.GetProperty("pricePerHour").GetDecimal() <= 140);
        }
    }

    [Fact]
    public async Task Profile_by_slug_returns_prices_verification_and_reviews()
    {
        var response = await _client.GetAsync("/api/teachers/ahmed-mohamed-ali");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ahmed-mohamed-ali", json.GetProperty("slug").GetString());
        Assert.True(json.GetProperty("prices").GetArrayLength() >= 5);
        Assert.True(json.GetProperty("verification").GetArrayLength() == 4);
        Assert.True(json.GetProperty("reviews").GetArrayLength() == 3);
        Assert.True(json.GetProperty("reviewCount").GetInt32() == 3);
    }

    [Fact]
    public async Task Unverified_seeded_teacher_is_flagged_as_unverified()
    {
        var response = await _client.GetAsync("/api/teachers/amira-fathy");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(json.GetProperty("verified").GetBoolean());
    }

    [Fact]
    public async Task Unknown_slug_returns_404()
    {
        var response = await _client.GetAsync("/api/teachers/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
