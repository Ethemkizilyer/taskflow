using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Contracts.Tasks;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly IValidator<CreateTaskRequest> _createValidator;
    private readonly IValidator<UpdateTaskRequest> _updateValidator;

    public TaskService(
        AppDbContext db,
        IValidator<CreateTaskRequest> createValidator,
        IValidator<UpdateTaskRequest> updateValidator)
    {
        _db = db;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<List<TaskResponse>> GetByProjectIdAsync(int projectId, int userId)
    {
        return await _db.TaskItems
            .Where(t => t.ProjectId == projectId && t.Project.OwnerId == userId)
            .Select(t => MapToResponse(t))
            .ToListAsync();
    }

    public async Task<TaskResponse?> CreateAsync(int projectId, int userId, CreateTaskRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);

        var projectExists = await _db.Projects
            .AnyAsync(p => p.Id == projectId && p.OwnerId == userId);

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

    public async Task<TaskResponse?> UpdateAsync(int id, int userId, UpdateTaskRequest request)
    {
        await _updateValidator.ValidateAndThrowAsync(request);

        var task = await _db.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id && t.Project.OwnerId == userId);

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

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var task = await _db.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id && t.Project.OwnerId == userId);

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