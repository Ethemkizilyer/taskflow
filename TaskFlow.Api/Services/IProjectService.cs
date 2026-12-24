using TaskFlow.Api.Contracts.Projects;

namespace TaskFlow.Api.Services;

public interface IProjectService
{
    Task<List<ProjectResponse>> GetAllAsync(int userId);
    Task<ProjectResponse?> GetByIdAsync(int id,int userId);
    Task<ProjectResponse> CreateAsync(int userId,CreateProjectRequest request);
    Task<ProjectResponse?> UpdateAsync(int id, int userId, UpdateProjectRequest request);
    Task<bool> DeleteAsync(int id, int userId);
}