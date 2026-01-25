using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Models.Entities;
using TaskManagerApi.Repositories.Interfaces;
using TaskEntity = TaskManagerApi.Models.Entities.Task;

namespace TaskManagerApi.Repositories.Implementations;

/// <summary>
/// Repository implementation for Task operations
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<(List<TaskEntity> Tasks, int TotalCount)> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        string? status = null,
        Guid? categoryId = null,
        string? priority = null,
        string? searchTerm = null,
        string sortBy = "DueDate",
        bool sortDescending = false)
    {
        var query = _context.Tasks
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .AsNoTracking();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(priority))
        {
            query = query.Where(t => t.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(lowerSearchTerm) ||
                t.Description.ToLower().Contains(lowerSearchTerm));
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();


        query = sortBy.ToLower() switch
        {
            "title" => sortDescending
                ? query.OrderByDescending(t => t.Title)
                : query.OrderBy(t => t.Title),
            "status" => sortDescending
                ? query.OrderByDescending(t => t.Status)
                : query.OrderBy(t => t.Status),
            "priority" => sortDescending
                ? query.OrderByDescending(t => t.Priority)
                : query.OrderBy(t => t.Priority),
            "createdat" => sortDescending
                ? query.OrderByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.CreatedAt),
            "duedate" => sortDescending
                ? query.OrderByDescending(t => t.DueDate)
                : query.OrderBy(t => t.DueDate),
            _ => sortDescending
                ? query.OrderByDescending(t => t.DueDate)
                : query.OrderBy(t => t.DueDate)
        };

        // Apply pagination
        var tasks = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (tasks, totalCount);
    }

    public async System.Threading.Tasks.Task<List<TaskEntity>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Tasks
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .AsNoTracking()
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<List<TaskEntity>> GetByCategoryIdAsync(Guid categoryId)
    {
        return await _context.Tasks
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .AsNoTracking()
            .Where(t => t.CategoryId == categoryId)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<TaskEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Tasks
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async System.Threading.Tasks.Task<TaskEntity> CreateAsync(TaskEntity task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();


        return (await GetByIdAsync(task.Id))!;
    }

    public async System.Threading.Tasks.Task<TaskEntity> UpdateAsync(TaskEntity task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();


        return (await GetByIdAsync(task.Id))!;
    }

    public async System.Threading.Tasks.Task<bool> DeleteAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async System.Threading.Tasks.Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Tasks.AnyAsync(t => t.Id == id);
    }
}
