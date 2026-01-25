using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerApi.Models.Entities;

/// <summary>
/// Represents a task category in the system
/// </summary>
[Table("Categories", Schema = "task-manager")]
public class Category
{
    /// <summary>
    /// Unique identifier for the category
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Category name (unique)
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Category description
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Hex color code for UI display (#RRGGBB)
    /// </summary>
    [MaxLength(7)]
    public string? Color { get; set; }

    /// <summary>
    /// Timestamp when the category was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the category was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Indicates if the category is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Navigation properties
    /// <summary>
    /// Tasks associated with this category
    /// </summary>
    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
