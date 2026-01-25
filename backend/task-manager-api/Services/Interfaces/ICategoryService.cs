using TaskManagerApi.Models.DTOs.Requests;
using TaskManagerApi.Models.DTOs.Responses;

namespace TaskManagerApi.Services.Interfaces;

/// <summary>
/// Service interface for Category business logic
/// </summary>
public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllCategoriesAsync(bool includeInactive = false);
    Task<CategoryResponse> GetCategoryByIdAsync(Guid id);
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);
    Task<CategoryResponse> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request);
    Task DeleteCategoryAsync(Guid id);
}
