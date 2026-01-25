using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models.DTOs.Requests;

/// <summary>
/// Request DTO for updating a task
/// </summary>
public class UpdateTaskRequest
{
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    public string? Title { get; set; }

    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 5000 characters")]
    public string? Description { get; set; }

    public Guid? CategoryId { get; set; }

    public DateTime? DueDate { get; set; }

    [RegularExpression("^(Pending|InProgress|Completed|Cancelled)$", ErrorMessage = "Status must be Pending, InProgress, Completed, or Cancelled")]
    public string? Status { get; set; }

    [RegularExpression("^(Low|Medium|High|Critical)$", ErrorMessage = "Priority must be Low, Medium, High, or Critical")]
    public string? Priority { get; set; }
}
