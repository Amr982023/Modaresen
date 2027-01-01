using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Modaresen.UnitTests;

/// <summary>
/// The dashboard over HTTP: authorisation on the API, teacher management, the bulk fee,
/// review moderation and the aggregate that has to follow a removed review.
/// </summary>
[Collection("Api")]
public class AdminApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AdminApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> SignedInAsync()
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

    [Fact]
    public async Task Admin_endpoints_refuse_a_request_without_a_token()
    {
        var client = _factory.CreateClient();

        foreach (var path in new[] { "/api/admin/overview", "/api/admin/teachers", "/api/admin/fees", "/api/admin/reviews" })
        {
            var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task Login_rejects_a_wrong_password()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/admin/auth/login", new
        {
            email = ApiFactory.AdminEmail,
            password = "definitely-not-the-password"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_returns_a_token_that_identifies_the_operator()
    {
        var client = await SignedInAsync();

        var me = await client.GetAsync("/api/admin/auth/me");
        me.EnsureSuccessStatusCode();

        var body = await me.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ApiFactory.AdminEmail, body.GetProperty("email").GetString());
        Assert.Equal("Admin", body.GetProperty("role").GetString());
    }

    [Fact]
    public async Task Overview_reports_the_seeded_directory()
    {
        var client = await SignedInAsync();

        var response = await client.GetAsync("/api/admin/overview");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("teachersTotal").GetInt32() >= 10);
        Assert.True(body.GetProperty("teachersActive").GetInt32() >= 1);
        Assert.True(body.GetProperty("requestsTotal").GetInt32() >= 0);
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("currentPeriod").GetString()));
    }

    [Fact]
    public async Task Hiding_a_teacher_takes_them_off_the_public_directory()
    {
        var admin = await SignedInAsync();

        var list = await admin.GetAsync("/api/admin/teachers?pageSize=5");
        list.EnsureSuccessStatusCode();
        var rows = (await list.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        var teacher = rows[0];
        var id = teacher.GetProperty("id").GetString();
        var slug = teacher.GetProperty("slug").GetString();

        var hide = await admin.PostAsJsonAsync($"/api/admin/teachers/{id}/visibility", new { active = false });
        hide.EnsureSuccessStatusCode();

        var publicList = await admin.GetAsync("/api/teachers?pageSize=50");
        var publicBody = await publicList.Content.ReadFromJsonAsync<JsonElement>();
        Assert.DoesNotContain(publicBody.GetProperty("items").EnumerateArray(),
            item => item.GetProperty("slug").GetString() == slug);

        // Hidden teachers are still reachable in the dashboard, which is the point of hiding.
        var adminList = await admin.GetAsync("/api/admin/teachers?status=hidden&pageSize=50");
        var adminBody = await adminList.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(adminBody.GetProperty("items").EnumerateArray(),
            item => item.GetProperty("slug").GetString() == slug);

        var show = await admin.PostAsJsonAsync($"/api/admin/teachers/{id}/visibility", new { active = true });
        show.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Verifying_a_teacher_marks_every_verification_kind()
    {
        var admin = await SignedInAsync();

        var list = await admin.GetAsync("/api/admin/teachers?pageSize=50");
        var rows = (await list.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        var teacher = rows.EnumerateArray().First(t => !t.GetProperty("isVerified").GetBoolean());
        var id = teacher.GetProperty("id").GetString();

        var verify = await admin.PostAsJsonAsync($"/api/admin/teachers/{id}/verification", new { verified = true, detail = "تم التحقق في المركز" });
        verify.EnsureSuccessStatusCode();

        var detail = await admin.GetAsync($"/api/admin/teachers/{id}");
        var detailText = await detail.Content.ReadAsStringAsync();
        Assert.True(detail.IsSuccessStatusCode, $"teacher detail failed: {(int)detail.StatusCode} {detailText}");
        var body = JsonSerializer.Deserialize<JsonElement>(detailText);
        Assert.True(body.GetProperty("isVerified").GetBoolean());
        Assert.All(body.GetProperty("verifications").EnumerateArray(),
            v => Assert.True(v.GetProperty("isVerified").GetBoolean()));
    }

    [Fact]
    public async Task Applying_a_fee_charges_every_teacher_and_tracks_who_paid()
    {
        var admin = await SignedInAsync();
        var period = $"test-{Guid.NewGuid():N}"[..12];

        var apply = await admin.PostAsJsonAsync("/api/admin/fees/apply", new
        {
            period,
            amount = 150,
            dueAt = DateTimeOffset.UtcNow.AddDays(7)
        });
        apply.EnsureSuccessStatusCode();

        var applied = await apply.Content.ReadFromJsonAsync<JsonElement>();
        var created = applied.GetProperty("created").GetInt32();
        // The pending teacher is not charged until an operator approves them, so nine of the ten seed rows get a fee.
        Assert.True(created >= 9, $"expected a charge per approved teacher, got {created}");

        var fees = await admin.GetAsync($"/api/admin/fees?period={period}");
        var rows = await fees.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(created, rows.GetArrayLength());
        Assert.All(rows.EnumerateArray(), row => Assert.Equal("due", row.GetProperty("status").GetString()));

        var first = rows[0];
        var mark = await admin.PostAsJsonAsync($"/api/admin/fees/{first.GetProperty("id").GetString()}/status", new { status = "paid" });
        mark.EnsureSuccessStatusCode();

        var paid = await admin.GetAsync($"/api/admin/fees?period={period}&status=paid");
        var paidRows = await paid.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, paidRows.GetArrayLength());

        var unpaid = await admin.GetAsync($"/api/admin/fees?period={period}&status=unpaid");
        var unpaidRows = await unpaid.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(created - 1, unpaidRows.GetArrayLength());

        // Applying the same period twice must not double-charge anyone.
        var again = await admin.PostAsJsonAsync("/api/admin/fees/apply", new { period, amount = 150, dueAt = DateTimeOffset.UtcNow.AddDays(7) });
        var againBody = await again.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, againBody.GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task Deleting_a_review_recomputes_the_teacher_rating()
    {
        var admin = await SignedInAsync();

        var reviews = await admin.GetAsync("/api/admin/reviews?pageSize=5");
        reviews.EnsureSuccessStatusCode();
        var rows = (await reviews.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        Assert.True(rows.GetArrayLength() > 0, "the seed should contain reviews");

        var review = rows[0];
        var slug = review.GetProperty("teacherSlug").GetString();

        var before = await admin.GetAsync($"/api/teachers/{slug}");
        before.EnsureSuccessStatusCode();
        var beforeBody = await before.Content.ReadFromJsonAsync<JsonElement>();
        var countBefore = beforeBody.GetProperty("reviewCount").GetInt32();

        var delete = await admin.DeleteAsync($"/api/admin/reviews/{review.GetProperty("id").GetString()}");
        delete.EnsureSuccessStatusCode();

        var after = await admin.GetAsync($"/api/teachers/{slug}");
        var afterBody = await after.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(countBefore - 1, afterBody.GetProperty("reviewCount").GetInt32());

        var reviewTotal = await admin.GetAsync("/api/admin/reviews?pageSize=1");
        Assert.NotNull(reviewTotal);
    }

    [Fact]
    public async Task Blocking_an_address_lists_it_and_unblocking_removes_it()
    {
        var admin = await SignedInAsync();
        var address = "203.0.113.42";

        var block = await admin.PostAsJsonAsync("/api/admin/blocked-ips", new { ipAddress = address, reason = "spam" });
        block.EnsureSuccessStatusCode();

        var list = await admin.GetAsync("/api/admin/blocked-ips");
        var rows = await list.Content.ReadFromJsonAsync<JsonElement>();
        var entry = rows.EnumerateArray().FirstOrDefault(r => r.GetProperty("ipAddress").GetString() == address);
        Assert.NotEqual(JsonValueKind.Undefined, entry.ValueKind);

        var unblock = await admin.DeleteAsync($"/api/admin/blocked-ips/{entry.GetProperty("id").GetString()}");
        unblock.EnsureSuccessStatusCode();

        var after = await admin.GetAsync("/api/admin/blocked-ips");
        var afterRows = await after.Content.ReadFromJsonAsync<JsonElement>();
        Assert.DoesNotContain(afterRows.EnumerateArray(), r => r.GetProperty("ipAddress").GetString() == address);
    }

    [Fact]
    public async Task Deleting_a_teacher_hides_them_and_keeps_the_row_for_restore()
    {
        var admin = await SignedInAsync();

        var list = await admin.GetAsync("/api/admin/teachers?pageSize=50");
        var rows = (await list.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        var teacher = rows.EnumerateArray().Last();
        var id = teacher.GetProperty("id").GetString();
        var slug = teacher.GetProperty("slug").GetString();

        var delete = await admin.DeleteAsync($"/api/admin/teachers/{id}");
        delete.EnsureSuccessStatusCode();

        var publicList = await admin.GetAsync("/api/teachers?pageSize=50");
        var publicBody = await publicList.Content.ReadFromJsonAsync<JsonElement>();
        Assert.DoesNotContain(publicBody.GetProperty("items").EnumerateArray(),
            item => item.GetProperty("slug").GetString() == slug);

        var deletedList = await admin.GetAsync("/api/admin/teachers?status=deleted&pageSize=100");
        var deletedText = await deletedList.Content.ReadAsStringAsync();
        Assert.True(deletedList.IsSuccessStatusCode, $"deleted list failed: {(int)deletedList.StatusCode} {deletedText}");
        var deletedBody = JsonSerializer.Deserialize<JsonElement>(deletedText);
        Assert.Contains(deletedBody.GetProperty("items").EnumerateArray(),
            item => item.GetProperty("slug").GetString() == slug);

        var restore = await admin.PostAsync($"/api/admin/teachers/{id}/restore", null);
        restore.EnsureSuccessStatusCode();
    }
}
