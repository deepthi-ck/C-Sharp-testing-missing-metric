using CSharpTesting.Application.DTOs;
using CSharpTesting.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSharpTesting.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects")]
public sealed class ProjectsController : ControllerBase
{
    private readonly ProjectService _projects;

    public ProjectsController(ProjectService projects) => _projects = projects;

    [HttpPost]
    public async Task<ActionResult<ProjectView>> Create([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
    {
        var view = await _projects.CreateAsync(User.Identity!.Name!, request, cancellationToken);
        return Ok(view);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProjectView>> Get(long id, CancellationToken cancellationToken)
    {
        return Ok(await _projects.GetAsync(id, cancellationToken));
    }

    [HttpGet("owner/{ownerId:long}/risk")]
    public async Task<ActionResult<int>> Risk(long ownerId, CancellationToken cancellationToken)
    {
        return Ok(await _projects.RiskForOwnerAsync(ownerId, cancellationToken));
    }
}
