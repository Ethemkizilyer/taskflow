using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.Contracts.Projects;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private static readonly List<Project> Projects = [];
    private static int _nextId = 1;

    [HttpGet]
    public ActionResult<List<ProjectResponse>> GetAll()
    {
        var response = Projects.Select(MapToResponse).ToList();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public ActionResult<ProjectResponse> GetById(int id)
    {
        var project = Projects.FirstOrDefault(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(project));
    }

    [HttpPost]
    public ActionResult<ProjectResponse> Create(CreateProjectRequest request)
    {
        var project = new Project
        {
            Id = _nextId++,
            Name = request.Name,
            Description = request.Description,
            CreatedAtUtc = DateTime.UtcNow
        };

        Projects.Add(project);

        var response = MapToResponse(project);

        return CreatedAtAction(
            nameof(GetById),
            new { id = project.Id },
            response);
    }

    [HttpPut("{id}")]
    public ActionResult<ProjectResponse> Update(int id, UpdateProjectRequest request)
    {
        var project = Projects.FirstOrDefault(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        project.Name = request.Name;
        project.Description = request.Description;

        return Ok(MapToResponse(project));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var project = Projects.FirstOrDefault(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        Projects.Remove(project);

        return NoContent();
    }

    private static ProjectResponse MapToResponse(Project project)
    {
        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAtUtc = project.CreatedAtUtc
        };
    }
}