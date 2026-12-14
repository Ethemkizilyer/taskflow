using TaskFlow.Api.Contracts.Tasks;

namespace TaskFlow.Api.Services;

public interface ITaskService
{
    Task<List<TaskResponse>> GetByProjectIdAsync(int projectId);
    Task<TaskResponse?> CreateAsync(int projectId, CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request);
    Task<bool> DeleteAsync(int id);
}