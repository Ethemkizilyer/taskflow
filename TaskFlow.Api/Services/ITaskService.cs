using TaskFlow.Api.Contracts.Tasks;

namespace TaskFlow.Api.Services;

public interface ITaskService
{
    Task<List<TaskResponse>> GetByProjectIdAsync(int projectId, int userId);
    Task<TaskResponse?> CreateAsync(int projectId, int userId, CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(int id, int userId, UpdateTaskRequest request);
    Task<bool> DeleteAsync(int id, int userId);
}