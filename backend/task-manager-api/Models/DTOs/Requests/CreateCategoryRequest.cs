using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models.DTOs.Requests;

/// <summary>
/// Request DTO for creating a category
/// </summary>
public class CreateCategoryRequest
{
    [Required(ErrorMessage = "Category name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color code (#RRGGBB)")]
    public string? Color { get; set; }
}
