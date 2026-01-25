using TaskManagerApi.Models.DTOs.Requests;
using TaskManagerApi.Models.DTOs.Responses;
using TaskManagerApi.Models.Entities;
using TaskManagerApi.Models.Exceptions;
using TaskManagerApi.Repositories.Interfaces;
using TaskManagerApi.Services.Interfaces;
using TaskEntity = TaskManagerApi.Models.Entities.Task;

namespace TaskManagerApi.Services.Implementations;

/// <summary>
/// Service implementation for Category business logic
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository categoryRepository,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<List<CategoryResponse>> GetAllCategoriesAsync(bool includeInactive = false)
    {
        try
        {
            var categories = await _categoryRepository.GetAllAsync(includeInactive);
            return categories.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving categories");
            throw;
        }
    }

    public async Task<CategoryResponse> GetCategoryByIdAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
            throw new NotFoundException($"Category with ID {id} not found");

        return MapToResponse(category);
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        try
        {

            if (await _categoryRepository.NameExistsAsync(request.Name))
                throw new ValidationException($"Category with name '{request.Name}' already exists");

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Color = request.Color,
                IsActive = true
            };

            var created = await _categoryRepository.CreateAsync(category);
            _logger.LogInformation("Category created: {CategoryId}", created.Id);

            return MapToResponse(created);
        }
        catch (Exception ex) when (ex is not ValidationException)
        {
            _logger.LogError(ex, "Error creating category");
            throw;
        }
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                throw new NotFoundException($"Category with ID {id} not found");


            if (!string.IsNullOrWhiteSpace(request.Name) &&
                request.Name != category.Name &&
                await _categoryRepository.NameExistsAsync(request.Name, id))
            {
                throw new ValidationException($"Category with name '{request.Name}' already exists");
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
                category.Name = request.Name;

            if (request.Description != null)
                category.Description = request.Description;

            if (request.Color != null)
                category.Color = request.Color;

            if (request.IsActive.HasValue)
                category.IsActive = request.IsActive.Value;

            var updated = await _categoryRepository.UpdateAsync(category);
            _logger.LogInformation("Category updated: {CategoryId}", updated.Id);

            return MapToResponse(updated);
        }
        catch (Exception ex) when (ex is not NotFoundException && ex is not ValidationException)
        {
            _logger.LogError(ex, "Error updating category {CategoryId}", id);
            throw;
        }
    }

    public async System.Threading.Tasks.Task DeleteCategoryAsync(Guid id)
    {
        try
        {
            var exists = await _categoryRepository.ExistsAsync(id);
            if (!exists)
                throw new NotFoundException($"Category with ID {id} not found");

            await _categoryRepository.DeleteAsync(id);
            _logger.LogInformation("Category deleted: {CategoryId}", id);
        }
        catch (Exception ex) when (ex is not NotFoundException)
        {
            _logger.LogError(ex, "Error deleting category {CategoryId}", id);
            throw;
        }
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            Color = category.Color,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}
