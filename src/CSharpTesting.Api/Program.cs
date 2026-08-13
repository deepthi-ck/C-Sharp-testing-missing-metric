using System.Security.Claims;
using System.Text.Encodings.Web;
using CSharpTesting.Application.Interfaces;
using CSharpTesting.Application.Services;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Enums;
using CSharpTesting.Infrastructure.Caching;
using CSharpTesting.Infrastructure.Persistence;
using CSharpTesting.Infrastructure.Repositories;
using CSharpTesting.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseInMemoryDatabase(builder.Configuration["Database:Name"] ?? "csharptesting"));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddSingleton<WorkQueue>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<ReportCache>();
builder.Services.AddScoped<AccessGuard>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddControllers();
builder.Services.AddAuthentication("Basic")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthHandler>("Basic", _ => { });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
});

var app = builder.Build();
app.UseMiddleware<CSharpTesting.Api.Middleware.ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();

public partial class Program;

public sealed class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IUserRepository _users;

    public BasicAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IUserRepository users)
        : base(options, logger, encoder)
    {
        _users = users;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var header))
        {
            return AuthenticateResult.NoResult();
        }

        var value = header.ToString();
        if (!value.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.Fail("scheme");
        }

        string pair;
        try
        {
            pair = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value["Basic ".Length..].Trim()));
        }
        catch
        {
            return AuthenticateResult.Fail("encoding");
        }

        var parts = pair.Split(':', 2);
        if (parts.Length != 2)
        {
            return AuthenticateResult.Fail("format");
        }

        var user = await _users.FindByUsernameAsync(parts[0], Context.RequestAborted);
        if (user is null || !user.Active)
        {
            return AuthenticateResult.Fail("user");
        }

        var expected = PasswordHasher.Hash(parts[1]);
        if (!PasswordHasher.EqualsFixedTime(expected, user.PasswordHash))
        {
            return AuthenticateResult.Fail("password");
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name));
    }
}
