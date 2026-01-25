using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerApi.Models.Entities;

/// <summary>
/// Represents a task in the system
/// </summary>
[Table("Tasks", Schema = "task-manager")]
public class Task
{
    /// <summary>
    /// Unique identifier for the task
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Task title
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed task description
    /// </summary>
    [Required]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to Category
    /// </summary>
    [Required]
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Foreign key to User (created by)
    /// </summary>
    [Required]
    public Guid CreatedByUserId { get; set; }

    /// <summary>
    /// Task due date
    /// </summary>
    [Required]
    public DateTime DueDate { get; set; }

    /// <summary>
    /// Task status: Pending, InProgress, Completed, Cancelled
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// Task priority: Low, Medium, High, Critical
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Priority { get; set; } = "Medium";

    /// <summary>
    /// Timestamp when the task was completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Timestamp when the task was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the task was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    /// <summary>
    /// Category associated with this task
    /// </summary>
    [ForeignKey(nameof(CategoryId))]
    public virtual Category Category { get; set; } = null!;

    /// <summary>
    /// User who created this task
    /// </summary>
    [ForeignKey(nameof(CreatedByUserId))]
    public virtual User CreatedByUser { get; set; } = null!;
}
