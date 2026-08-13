using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using CSharpTesting.Application.DTOs;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Enums;
using CSharpTesting.Infrastructure.Persistence;
using CSharpTesting.Infrastructure.Security;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CSharpTesting.FunctionalTests;

public sealed class ApiJourneyTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;

    public ApiJourneyTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!db.Users.Any(u => u.Username == "fn-manager"))
        {
            db.Users.Add(new UserAccount
            {
                Username = "fn-manager",
                PasswordHash = PasswordHasher.Hash("local-test"),
                Role = Role.Manager,
                Active = true
            });
            db.SaveChanges();
        }
    }

    [Fact]
    public async Task CreateProjectThenTaskThenList()
    {
        _client.DefaultRequestHeaders.Authorization = Basic("fn-manager", "local-test");
        var created = await _client.PostAsJsonAsync("/api/projects", new CreateProjectRequest("Roadmap", "Q3"));
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var project = await created.Content.ReadFromJsonAsync<ProjectView>();
        Assert.NotNull(project);
        var task = await _client.PostAsJsonAsync($"/api/projects/{project!.Id}/tasks", new CreateTaskRequest("Design schema", 5, 2));
        Assert.Equal(HttpStatusCode.OK, task.StatusCode);
        var listed = await _client.GetAsync($"/api/projects/{project.Id}/tasks");
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
    }

    [Fact]
    public async Task InvalidTitleIsRejected()
    {
        _client.DefaultRequestHeaders.Authorization = Basic("fn-manager", "local-test");
        var created = await _client.PostAsJsonAsync("/api/projects", new CreateProjectRequest("Board", ""));
        var project = await created.Content.ReadFromJsonAsync<ProjectView>();
        var bad = await _client.PostAsJsonAsync($"/api/projects/{project!.Id}/tasks", new CreateTaskRequest("", 1, 3));
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
    }

    private static AuthenticationHeaderValue Basic(string user, string password)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(user + ":" + password));
        return new AuthenticationHeaderValue("Basic", token);
    }
}
