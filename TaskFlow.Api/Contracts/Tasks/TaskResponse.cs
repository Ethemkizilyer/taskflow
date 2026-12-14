using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;
namespace TaskFlow.Api.Contracts.Tasks;


public class TaskResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int ProjectId { get; set; }
}