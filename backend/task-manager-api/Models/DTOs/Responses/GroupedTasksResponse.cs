namespace TaskManagerApi.Models.DTOs.Responses;

/// <summary>
/// Grouped tasks by category
/// </summary>
public class GroupedTasksResponse
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryColor { get; set; }
    public int TaskCount { get; set; }
    public List<TaskResponse> Tasks { get; set; } = new();
}
