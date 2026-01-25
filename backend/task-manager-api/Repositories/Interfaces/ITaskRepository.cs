using TaskManagerApi.Models.Entities;
using TaskEntity = TaskManagerApi.Models.Entities.Task;

namespace TaskManagerApi.Repositories.Interfaces;

/// <summary>
/// Repository interface for Task operations
/// </summary>
public interface ITaskRepository
{
    System.Threading.Tasks.Task<(List<TaskEntity> Tasks, int TotalCount)> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        string? status = null,
        Guid? categoryId = null,
        string? priority = null,
        string? searchTerm = null,
        string sortBy = "DueDate",
        bool sortDescending = false);

    System.Threading.Tasks.Task<List<TaskEntity>> GetByUserIdAsync(Guid userId);
    System.Threading.Tasks.Task<List<TaskEntity>> GetByCategoryIdAsync(Guid categoryId);
    System.Threading.Tasks.Task<TaskEntity?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task<TaskEntity> CreateAsync(TaskEntity task);
    System.Threading.Tasks.Task<TaskEntity> UpdateAsync(TaskEntity task);
    System.Threading.Tasks.Task<bool> DeleteAsync(Guid id);
    System.Threading.Tasks.Task<bool> ExistsAsync(Guid id);
}
