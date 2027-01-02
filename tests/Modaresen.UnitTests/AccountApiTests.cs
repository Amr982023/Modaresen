using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Modaresen.UnitTests;

/// <summary>
/// The account endpoints around a forgotten password, a password change and one request's details.
/// </summary>
[Collection("Api")]
public class AccountApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AccountApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> SignedInStudentAsync()
    {
        var client = _factory.CreateClient();
        var register = await client.PostAsJsonAsync("/api/student-accounts/register", new
        {
            email = $"student-{Guid.NewGuid():N}@modaresen.test",
            displayName = "طالب اختبار",
            password = "Student-For-Tests-123!"
        });
        register.EnsureSuccessStatusCode();
        var body = await register.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return client;
    }

    [Fact]
    public async Task Forgot_password_answers_the_same_for_any_address()
    {
        var client = _factory.CreateClient();
        var unknown = await client.PostAsJsonAsync("/api/student-accounts/forgot-password", new
        {
            email = $"nobody-{Guid.NewGuid():N}@modaresen.test"
        });
        var teacher = await client.PostAsJsonAsync("/api/teacher-accounts/forgot-password", new
        {
            email = $"nobody-{Guid.NewGuid():N}@modaresen.test"
        });

        Assert.Equal(HttpStatusCode.OK, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, teacher.StatusCode);
    }

    [Fact]
    public async Task A_made_up_reset_token_is_refused()
    {
        var client = _factory.CreateClient();
        var student = await client.PostAsJsonAsync("/api/student-accounts/reset-password", new
        {
            token = "not-a-real-token",
            password = "Another-Password-123!"
        });
        var teacher = await client.PostAsJsonAsync("/api/teacher-accounts/reset-password", new
        {
            token = "not-a-real-token",
            password = "Another-Password-123!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, student.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, teacher.StatusCode);
    }

    [Fact]
    public async Task Changing_a_password_needs_the_current_one_and_a_session()
    {
        var anonymous = _factory.CreateClient();
        var withoutToken = await anonymous.PostAsJsonAsync("/api/student-accounts/change-password", new
        {
            currentPassword = "wrong",
            newPassword = "Another-Password-123!"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, withoutToken.StatusCode);

        var student = await SignedInStudentAsync();
        var wrongCurrent = await student.PostAsJsonAsync("/api/student-accounts/change-password", new
        {
            currentPassword = "definitely-not-the-password",
            newPassword = "Another-Password-123!"
        });
        Assert.Equal(HttpStatusCode.BadRequest, wrongCurrent.StatusCode);
    }

    [Fact]
    public async Task A_student_can_rename_themselves()
    {
        var student = await SignedInStudentAsync();

        var rename = await student.PutAsJsonAsync("/api/student-accounts/me", new { displayName = "اسم جديد" });
        Assert.Equal(HttpStatusCode.NoContent, rename.StatusCode);

        var me = await student.GetAsync("/api/student-accounts/me");
        me.EnsureSuccessStatusCode();
        var body = await me.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("اسم جديد", body.GetProperty("displayName").GetString());
    }

    [Fact]
    public async Task Request_details_are_only_for_the_signed_in_student()
    {
        var anonymous = _factory.CreateClient();
        var withoutToken = await anonymous.GetAsync($"/api/student-accounts/me/requests/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Unauthorized, withoutToken.StatusCode);

        var student = await SignedInStudentAsync();
        var unknown = await student.GetAsync($"/api/student-accounts/me/requests/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task A_teacher_can_ask_for_a_verification_mail_but_not_verify_a_made_up_token()
    {
        var client = _factory.CreateClient();
        var anonymousResend = await client.PostAsync("/api/teacher-accounts/resend-verification", null);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResend.StatusCode);

        var bogus = await client.PostAsJsonAsync("/api/teacher-accounts/verify-email", new { token = "not-a-real-token" });
        Assert.Equal(HttpStatusCode.BadRequest, bogus.StatusCode);
    }
}
