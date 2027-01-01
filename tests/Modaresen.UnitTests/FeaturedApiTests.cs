using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Modaresen.UnitTests;

/// <summary>
/// The paid featured package: off by default, plans defined by the admin, and a subscription
/// that only becomes active when an admin confirms the Vodafone Cash transfer.
/// </summary>
[Collection("Api")]
public class FeaturedApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public FeaturedApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> AdminAsync()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/admin/auth/login", new
        {
            email = ApiFactory.AdminEmail,
            password = ApiFactory.AdminPassword
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return client;
    }

    private async Task<(HttpClient Client, Guid TeacherId)> TeacherAsync()
    {
        var client = _factory.CreateClient();
        var email = $"featured-{Guid.NewGuid():N}@modaresen.test";
        var register = await client.PostAsJsonAsync("/api/teacher-accounts/register", new
        {
            name = "مدرس باقة",
            email,
            password = "Teacher-For-Tests-123!",
            phone = "01100000000",
            headline = "مدرس فيزياء",
            homeAreaId = 1,
            bio = "نبذة"
        });
        register.EnsureSuccessStatusCode();
        var registered = await register.Content.ReadFromJsonAsync<JsonElement>();

        var login = await client.PostAsJsonAsync("/api/teacher-accounts/login", new { email, password = "Teacher-For-Tests-123!" });
        login.EnsureSuccessStatusCode();
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return (client, registered.GetProperty("teacherId").GetGuid());
    }

    private static async Task<JsonElement> CreatePlanAsync(HttpClient admin, string name, decimal price, int days)
    {
        var response = await admin.PostAsJsonAsync("/api/admin/featured/plans", new
        {
            name,
            price,
            durationDays = days,
            grants = "شارة مميز وترتيب أول في البحث",
            sortOrder = 1
        });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task The_plans_list_is_empty_and_subscribing_is_refused_while_the_switch_is_off()
    {
        var anonymous = _factory.CreateClient();
        var plans = await anonymous.GetAsync("/api/featured/plans");
        plans.EnsureSuccessStatusCode();
        var body = await plans.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, body.GetArrayLength());

        var (teacher, _) = await TeacherAsync();
        var subscribe = await teacher.PostAsJsonAsync("/api/featured/subscribe", new
        {
            planId = Guid.NewGuid(),
            paymentReference = "VF-123"
        });
        Assert.False(subscribe.IsSuccessStatusCode);
    }

    [Fact]
    public async Task An_admin_can_define_a_plan_and_it_appears_in_the_admin_payload()
    {
        var admin = await AdminAsync();
        var created = await CreatePlanAsync(admin, $"باقة {Guid.NewGuid():N}"[..20], 150m, 30);
        Assert.NotEqual(Guid.Empty, created.GetProperty("id").GetGuid());

        var payload = await admin.GetFromJsonAsync<JsonElement>("/api/admin/featured");
        Assert.False(payload.GetProperty("enabled").GetBoolean());
        var plans = payload.GetProperty("plans");
        Assert.True(plans.GetArrayLength() > 0);
        Assert.Contains(plans.EnumerateArray(), p => p.GetProperty("id").GetGuid() == created.GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task An_admin_can_grant_a_subscription_and_it_is_active_at_once()
    {
        var admin = await AdminAsync();
        var plan = await CreatePlanAsync(admin, $"باقة منح {Guid.NewGuid():N}"[..22], 200m, 30);
        var (teacher, teacherId) = await TeacherAsync();

        var grant = await admin.PostAsJsonAsync("/api/admin/featured/subscriptions/grant", new
        {
            teacherId,
            planId = plan.GetProperty("id").GetGuid(),
            note = "دفع كاش في المكتب"
        });
        grant.EnsureSuccessStatusCode();

        var mine = await teacher.GetFromJsonAsync<JsonElement>("/api/featured/me");
        Assert.Equal("Active", mine.GetProperty("status").GetString());
        Assert.True(mine.GetProperty("isActiveNow").GetBoolean());
        Assert.Equal(200m, mine.GetProperty("pricePaid").GetDecimal());
        Assert.NotEqual(JsonValueKind.Null, mine.GetProperty("expiresAt").ValueKind);
    }

    [Fact]
    public async Task A_granted_subscription_shows_in_the_admin_list_with_the_teacher_name()
    {
        var admin = await AdminAsync();
        var plan = await CreatePlanAsync(admin, $"باقة قائمة {Guid.NewGuid():N}"[..22], 100m, 15);
        var (_, teacherId) = await TeacherAsync();
        await admin.PostAsJsonAsync("/api/admin/featured/subscriptions/grant", new { teacherId, planId = plan.GetProperty("id").GetGuid(), note = "" });

        var payload = await admin.GetFromJsonAsync<JsonElement>("/api/admin/featured");
        var rows = payload.GetProperty("subscriptions");
        var row = rows.EnumerateArray().FirstOrDefault(r => r.GetProperty("teacherId").GetGuid() == teacherId);
        Assert.Equal("مدرس باقة", row.GetProperty("teacherName").GetString());
        Assert.Equal("Active", row.GetProperty("status").GetString());
    }
}
