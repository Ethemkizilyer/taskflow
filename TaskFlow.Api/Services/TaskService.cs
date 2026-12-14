using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Contracts.Tasks;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TaskResponse>> GetByProjectIdAsync(int projectId)
    {
        return await _db.TaskItems
            .Where(t => t.ProjectId == projectId)
            .Select(t => MapToResponse(t))
            .ToListAsync();
    }

    public async Task<TaskResponse?> CreateAsync(int projectId, CreateTaskRequest request)
    {
        var projectExists = await _db.Projects.AnyAsync(p => p.Id == projectId);

        if (!projectExists)
        {
            return null;
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Status = TaskStatus.Todo,
            CreatedAtUtc = DateTime.UtcNow,
            ProjectId = projectId
        };

        _db.TaskItems.Add(task);
        await _db.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request)
    {
        var task = await _db.TaskItems.FindAsync(id);

        if (task is null)
        {
            return null;
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;

        await _db.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);

        if (task is null)
        {
            return false;
        }

        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync();

        return true;
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            CreatedAtUtc = task.CreatedAtUtc,
            ProjectId = task.ProjectId
        };
    }
}