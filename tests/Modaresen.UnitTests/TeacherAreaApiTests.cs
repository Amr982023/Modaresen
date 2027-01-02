using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Modaresen.UnitTests;

/// <summary>
/// The teacher area over HTTP: what a signed-in teacher may read and change about their own
/// profile, and that none of it is reachable without their token.
/// </summary>
[Collection("Api")]
public class TeacherAreaApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public TeacherAreaApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> SignedInTeacherAsync()
    {
        var client = _factory.CreateClient();
        var email = $"teacher-{Guid.NewGuid():N}@modaresen.test";

        var register = await client.PostAsJsonAsync("/api/teacher-accounts/register", new
        {
            name = "مدرس اختبار",
            email,
            password = "Teacher-For-Tests-123!",
            phone = "01000000000",
            headline = "مدرس رياضيات للثانوي",
            homeAreaId = 1,
            bio = "نبذة قصيرة"
        });
        register.EnsureSuccessStatusCode();

        var login = await client.PostAsJsonAsync("/api/teacher-accounts/login", new
        {
            email,
            password = "Teacher-For-Tests-123!"
        });
        login.EnsureSuccessStatusCode();
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return client;
    }

    private static async Task<JsonElement> MeAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/teacher-accounts/me");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task Lookups_are_public_and_carry_the_areas_a_price_needs()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/lookups");

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEmpty(body.GetProperty("subjects").EnumerateArray());
        Assert.NotEmpty(body.GetProperty("grades").EnumerateArray());
        Assert.NotEmpty(body.GetProperty("areas").EnumerateArray());
    }

    [Fact]
    public async Task The_teacher_area_refuses_a_request_without_a_token()
    {
        var client = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/teacher-accounts/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/teacher-accounts/requests")).StatusCode);
        var setPrice = await client.PostAsJsonAsync("/api/teacher-accounts/prices", new
        {
            subjectId = 1, gradeId = 1, areaId = 1, mode = 1, pricePerHour = 150m
        });
        Assert.Equal(HttpStatusCode.Unauthorized, setPrice.StatusCode);
    }

    [Fact]
    public async Task A_new_teacher_sees_their_own_status_and_has_no_price_yet()
    {
        var client = await SignedInTeacherAsync();
        var me = await MeAsync(client);

        Assert.Equal("PendingReview", me.GetProperty("publicationStatus").GetString());
        Assert.Equal("مدرس اختبار", me.GetProperty("name").GetString());
        Assert.Equal(0, me.GetProperty("prices").GetArrayLength());
    }

    [Fact]
    public async Task A_teacher_can_set_a_price_and_it_comes_back_with_its_names()
    {
        var client = await SignedInTeacherAsync();

        var set = await client.PostAsJsonAsync("/api/teacher-accounts/prices", new
        {
            subjectId = 1, gradeId = 1, areaId = 1, mode = 1, pricePerHour = 150m
        });
        set.EnsureSuccessStatusCode();

        var me = await MeAsync(client);
        var prices = me.GetProperty("prices");
        Assert.Equal(1, prices.GetArrayLength());
        var price = prices[0];
        Assert.Equal(150m, price.GetProperty("pricePerHour").GetDecimal());
        Assert.Equal("حضوري", price.GetProperty("modeName").GetString());
        Assert.False(string.IsNullOrWhiteSpace(price.GetProperty("subjectName").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(price.GetProperty("areaName").GetString()));
    }

    [Fact]
    public async Task Setting_the_same_price_twice_updates_it_instead_of_duplicating_it()
    {
        var client = await SignedInTeacherAsync();

        await client.PostAsJsonAsync("/api/teacher-accounts/prices", new { subjectId = 1, gradeId = 1, areaId = 1, mode = 1, pricePerHour = 150m });
        var second = await client.PostAsJsonAsync("/api/teacher-accounts/prices", new { subjectId = 1, gradeId = 1, areaId = 1, mode = 1, pricePerHour = 200m });
        Assert.True(second.IsSuccessStatusCode, await second.Content.ReadAsStringAsync());

        var me = await MeAsync(client);
        var prices = me.GetProperty("prices");
        Assert.Equal(1, prices.GetArrayLength());
        Assert.Equal(200m, prices[0].GetProperty("pricePerHour").GetDecimal());
    }

    [Fact]
    public async Task Removing_a_price_takes_it_off_the_profile()
    {
        var client = await SignedInTeacherAsync();
        await client.PostAsJsonAsync("/api/teacher-accounts/prices", new { subjectId = 1, gradeId = 1, areaId = 1, mode = 1, pricePerHour = 150m });

        var delete = await client.DeleteAsync("/api/teacher-accounts/prices?subjectId=1&gradeId=1&areaId=1&mode=1");
        delete.EnsureSuccessStatusCode();

        var me = await MeAsync(client);
        Assert.Equal(0, me.GetProperty("prices").GetArrayLength());
    }

    [Fact]
    public async Task A_teacher_can_edit_their_own_profile()
    {
        var client = await SignedInTeacherAsync();

        var update = await client.PutAsJsonAsync("/api/teacher-accounts/profile", new
        {
            headline = "مدرس فيزياء",
            bio = "خبرة عشر سنين",
            yearsExperience = 10,
            availableNow = false,
            homeAreaId = 2,
            photoUrl = "/img/t1.png"
        });
        update.EnsureSuccessStatusCode();

        var me = await MeAsync(client);
        Assert.Equal("مدرس فيزياء", me.GetProperty("headline").GetString());
        Assert.Equal(10, me.GetProperty("yearsExperience").GetInt32());
        Assert.False(me.GetProperty("availableNow").GetBoolean());
        Assert.Equal(2, me.GetProperty("homeAreaId").GetInt32());
        Assert.Equal("/img/t1.png", me.GetProperty("photoUrl").GetString());
        Assert.Equal("PendingReview", me.GetProperty("publicationStatus").GetString());
    }

    [Fact]
    public async Task Confirming_a_lesson_needs_a_teacher_token()
    {
        var anonymous = _factory.CreateClient();
        var withoutToken = await anonymous.PostAsync($"/api/contact-requests/{Guid.NewGuid()}/teacher-confirm", null);
        Assert.Equal(HttpStatusCode.Unauthorized, withoutToken.StatusCode);

        var teacher = await SignedInTeacherAsync();
        var unknownRequest = await teacher.PostAsync($"/api/contact-requests/{Guid.NewGuid()}/teacher-confirm", null);
        Assert.Equal(HttpStatusCode.BadRequest, unknownRequest.StatusCode);
    }
}
