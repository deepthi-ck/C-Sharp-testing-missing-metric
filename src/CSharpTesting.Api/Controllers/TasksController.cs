using CSharpTesting.Application.DTOs;
using CSharpTesting.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSharpTesting.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:long}/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly TaskService _tasks;

    public TasksController(TaskService tasks) => _tasks = tasks;

    [HttpPost]
    public async Task<ActionResult<TaskView>> Create(long projectId, [FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _tasks.CreateAsync(User.Identity!.Name!, projectId, request, cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskView>>> List(long projectId, CancellationToken cancellationToken)
    {
        return Ok(await _tasks.ListAsync(projectId, cancellationToken));
    }
}
