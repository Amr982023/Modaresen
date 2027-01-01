using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using Xunit.Abstractions;

namespace Modaresen.UnitTests;

[Collection("Api")]
public class TmpDiagTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly ITestOutputHelper _out;
    public TmpDiagTests(ApiFactory factory, ITestOutputHelper output) { _factory = factory; _out = output; }

    [Fact]
    public async Task Diag_teachers_list()
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/admin/auth/login", new { email = ApiFactory.AdminEmail, password = ApiFactory.AdminPassword });
        var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await client.GetAsync("/api/admin/teachers?pageSize=5");
        var body = await res.Content.ReadAsStringAsync();
        _out.WriteLine($"STATUS={(int)res.StatusCode}");
        _out.WriteLine(body.Length > 600 ? body[..600] : body);
    }
}
