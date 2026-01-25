using TaskManagerApi.Models.DTOs.Requests;
using TaskManagerApi.Models.DTOs.Responses;

namespace TaskManagerApi.Services.Interfaces;

/// <summary>
/// Service interface for Task business logic
/// </summary>
public interface ITaskService
{
    Task<PaginatedResponse<TaskResponse>> GetAllTasksAsync(
        int page = 1,
        int pageSize = 20,
        string? status = null,
        Guid? categoryId = null,
        string? priority = null,
        string? searchTerm = null,
        string sortBy = "DueDate",
        bool sortDescending = false);

    Task<List<GroupedTasksResponse>> GetTasksGroupedByCategoryAsync(
        string? status = null,
        string? priority = null);

    Task<TaskResponse> GetTaskByIdAsync(Guid id);
    Task<List<TaskResponse>> GetTasksByUserIdAsync(Guid userId);
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request, Guid createdByUserId);
    Task<TaskResponse> UpdateTaskAsync(Guid id, UpdateTaskRequest request, Guid userId);
    Task DeleteTaskAsync(Guid id, Guid userId);
    Task<TaskResponse> CompleteTaskAsync(Guid id, Guid userId);
}
