using TaskManagerApi.Models.DTOs.Requests;
using TaskManagerApi.Models.DTOs.Responses;
using TaskManagerApi.Models.Entities;
using TaskManagerApi.Models.Exceptions;
using TaskManagerApi.Repositories.Interfaces;
using TaskManagerApi.Services.Interfaces;
using TaskEntity = TaskManagerApi.Models.Entities.Task;

namespace TaskManagerApi.Services.Implementations;

// Service implementation with proper Task entity alias to avoid ambiguity
/// <summary>
/// Service implementation for Task business logic
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        ITaskRepository taskRepository,
        ICategoryRepository categoryRepository,
        ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<PaginatedResponse<TaskResponse>> GetAllTasksAsync(
        int page = 1,
        int pageSize = 20,
        string? status = null,
        Guid? categoryId = null,
        string? priority = null,
        string? searchTerm = null,
        string sortBy = "DueDate",
        bool sortDescending = false)
    {
        try
        {
            var (tasks, totalCount) = await _taskRepository.GetAllAsync(
                page, pageSize, status, categoryId,
                priority, searchTerm, sortBy, sortDescending);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PaginatedResponse<TaskResponse>
            {
                Data = tasks.Select(MapToResponse).ToList(),
                Meta = new PaginationMeta
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPreviousPage = page > 1,
                    HasNextPage = page < totalPages
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks");
            throw;
        }
    }

    public async Task<List<GroupedTasksResponse>> GetTasksGroupedByCategoryAsync(
        string? status = null,
        string? priority = null)
    {
        try
        {
            var (tasks, _) = await _taskRepository.GetAllAsync(
                page: 1,
                pageSize: int.MaxValue,
                status: status,
                priority: priority);

            var grouped = tasks
                .GroupBy(t => new { t.CategoryId, t.Category.Name, t.Category.Color })
                .Select(g => new GroupedTasksResponse
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    CategoryColor = g.Key.Color,
                    TaskCount = g.Count(),
                    Tasks = g.Select(MapToResponse).OrderBy(t => t.DueDate).ToList()
                })
                .OrderBy(g => g.CategoryName)
                .ToList();

            return grouped;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving grouped tasks");
            throw;
        }
    }

    public async Task<TaskResponse> GetTaskByIdAsync(Guid id)
    {
        TaskEntity? task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
            throw new NotFoundException($"Task with ID {id} not found");

        return MapToResponse(task);
    }

    public async Task<List<TaskResponse>> GetTasksByUserIdAsync(Guid userId)
    {
        try
        {
            List<TaskEntity> tasks = await _taskRepository.GetByUserIdAsync(userId);
            return tasks.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks for user {UserId}", userId);
            throw;
        }
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request, Guid createdByUserId)
    {
        try
        {
            // Validate category exists
            if (!await _categoryRepository.ExistsAsync(request.CategoryId))
                throw new ValidationException($"Category with ID {request.CategoryId} not found");

            // Validate due date is in the future
            if (request.DueDate <= DateTime.UtcNow)
                throw new ValidationException("Due date must be in the future");

            var task = new TaskEntity
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                CategoryId = request.CategoryId,
                CreatedByUserId = createdByUserId,
                DueDate = request.DueDate.ToUniversalTime(),
                Priority = request.Priority,
                Status = request.Status
            };

            TaskEntity created = await _taskRepository.CreateAsync(task);
            _logger.LogInformation("Task created: {TaskId} by user {UserId}", created.Id, createdByUserId);

            return MapToResponse(created);
        }
        catch (Exception ex) when (ex is not ValidationException)
        {
            _logger.LogError(ex, "Error creating task");
            throw;
        }
    }

    public async Task<TaskResponse> UpdateTaskAsync(Guid id, UpdateTaskRequest request, Guid userId)
    {
        try
        {
            TaskEntity? task = await _taskRepository.GetByIdAsync(id);
            if (task is null)
                throw new NotFoundException($"Task with ID {id} not found");

            if (request.CategoryId.HasValue &&
                !await _categoryRepository.ExistsAsync(request.CategoryId.Value))
            {
                throw new ValidationException($"Category with ID {request.CategoryId} not found");
            }

            if (!string.IsNullOrWhiteSpace(request.Title))
                task.Title = request.Title;

            if (!string.IsNullOrWhiteSpace(request.Description))
                task.Description = request.Description;

            if (request.CategoryId.HasValue)
                task.CategoryId = request.CategoryId.Value;

            if (request.DueDate.HasValue)
            {
                if (request.DueDate.Value <= DateTime.UtcNow && task.Status != "Completed")
                    throw new ValidationException("Due date must be in the future for non-completed tasks");

                task.DueDate = request.DueDate.Value.ToUniversalTime();
            }

            if (!string.IsNullOrWhiteSpace(request.Priority))
                task.Priority = request.Priority;

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                task.Status = request.Status;

                if (request.Status == "Completed" && task.CompletedAt == null)
                    task.CompletedAt = DateTime.UtcNow;
                else if (request.Status != "Completed")
                    task.CompletedAt = null;
            }

            TaskEntity updated = await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task updated: {TaskId} by user {UserId}", updated.Id, userId);

            return MapToResponse(updated);
        }
        catch (Exception ex) when (ex is not NotFoundException && ex is not ValidationException)
        {
            _logger.LogError(ex, "Error updating task {TaskId}", id);
            throw;
        }
    }

    public async System.Threading.Tasks.Task DeleteTaskAsync(Guid id, Guid userId)
    {
        try
        {
            var exists = await _taskRepository.ExistsAsync(id);
            if (!exists)
                throw new NotFoundException($"Task with ID {id} not found");

            await _taskRepository.DeleteAsync(id);
            _logger.LogInformation("Task deleted: {TaskId} by user {UserId}", id, userId);
        }
        catch (Exception ex) when (ex is not NotFoundException)
        {
            _logger.LogError(ex, "Error deleting task {TaskId}", id);
            throw;
        }
    }

    public async Task<TaskResponse> CompleteTaskAsync(Guid id, Guid userId)
    {
        try
        {
            TaskEntity? task = await _taskRepository.GetByIdAsync(id);
            if (task is null)
                throw new NotFoundException($"Task with ID {id} not found");

            if (task.Status == "Completed")
                throw new ValidationException("Task is already completed");

            task.Status = "Completed";
            task.CompletedAt = DateTime.UtcNow;

            TaskEntity updated = await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task completed: {TaskId} by user {UserId}", updated.Id, userId);

            return MapToResponse(updated);
        }
        catch (Exception ex) when (ex is not NotFoundException && ex is not ValidationException)
        {
            _logger.LogError(ex, "Error completing task {TaskId}", id);
            throw;
        }
    }

    private static TaskResponse MapToResponse(TaskEntity task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            CategoryId = task.CategoryId,
            CategoryName = task.Category?.Name ?? string.Empty,
            CategoryColor = task.Category?.Color,
            CreatedByUserId = task.CreatedByUserId,
            CreatedByUsername = task.CreatedByUser?.Username ?? string.Empty,
            CreatedByFullName = task.CreatedByUser != null
                ? $"{task.CreatedByUser.FirstName} {task.CreatedByUser.LastName}".Trim()
                : string.Empty,
            DueDate = task.DueDate,
            Status = task.Status,
            Priority = task.Priority,
            CompletedAt = task.CompletedAt,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
