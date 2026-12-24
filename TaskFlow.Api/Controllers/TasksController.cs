using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.Contracts.Tasks;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers;

[Authorize]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpGet("api/projects/{projectId}/tasks")]
    public async Task<ActionResult<List<TaskResponse>>> GetByProject(int projectId)
    {
        return Ok(await _taskService.GetByProjectIdAsync(projectId, GetUserId()));
    }

    [HttpPost("api/projects/{projectId}/tasks")]
    public async Task<ActionResult<TaskResponse>> Create(int projectId, CreateTaskRequest request)
    {
        var response = await _taskService.CreateAsync(projectId, GetUserId(), request);

        if (response is null)
        {
            return NotFound();
        }

        return Created($"/api/tasks/{response.Id}", response);
    }

    [HttpPut("api/tasks/{id}")]
    public async Task<ActionResult<TaskResponse>> Update(int id, UpdateTaskRequest request)
    {
        var task = await _taskService.UpdateAsync(id, GetUserId(), request);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpDelete("api/tasks/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.DeleteAsync(id, GetUserId());

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}