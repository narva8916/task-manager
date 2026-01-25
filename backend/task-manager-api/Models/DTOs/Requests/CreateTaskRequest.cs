using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models.DTOs.Requests;

/// <summary>
/// Request DTO for creating a task
/// </summary>
public class CreateTaskRequest
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 5000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    public Guid CategoryId { get; set; }

    [Required(ErrorMessage = "Due date is required")]
    public DateTime DueDate { get; set; }

    [Required(ErrorMessage = "Priority is required")]
    [RegularExpression("^(Low|Medium|High|Critical)$", ErrorMessage = "Priority must be Low, Medium, High, or Critical")]
    public string Priority { get; set; } = "Medium";

    [Required(ErrorMessage = "Status is required")]
    [RegularExpression("^(Pending|InProgress|Completed|Cancelled)$", ErrorMessage = "Status must be Pending, InProgress, Completed, or Cancelled")]
    public string Status { get; set; } = "Pending";
}
