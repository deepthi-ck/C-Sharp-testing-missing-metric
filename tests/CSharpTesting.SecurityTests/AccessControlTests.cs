using System.Net;
using System.Net.Http.Headers;
using System.Text;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Enums;
using CSharpTesting.Infrastructure.Persistence;
using CSharpTesting.Infrastructure.Security;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CSharpTesting.SecurityTests;

public sealed class AccessControlTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AccessControlTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(_ => { }).CreateClient();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!db.Users.Any(u => u.Username == "sec-admin"))
        {
            db.Users.Add(new UserAccount
            {
                Username = "sec-admin",
                PasswordHash = PasswordHasher.Hash("local-test"),
                Role = Role.Admin,
                Active = true
            });
            db.Users.Add(new UserAccount
            {
                Username = "sec-member",
                PasswordHash = PasswordHasher.Hash("local-test"),
                Role = Role.Member,
                Active = true
            });
            db.SaveChanges();
        }
    }

    [Fact]
    public async Task HealthIsPublic()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ProjectsRequireAuthentication()
    {
        var response = await _client.GetAsync("/api/projects/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MemberCannotCallAdmin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/notifications");
        request.Headers.Authorization = Basic("sec-member", "local-test");
        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminCanCallAdmin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/notifications");
        request.Headers.Authorization = Basic("sec-admin", "local-test");
        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static AuthenticationHeaderValue Basic(string user, string password)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(user + ":" + password));
        return new AuthenticationHeaderValue("Basic", token);
    }
}
