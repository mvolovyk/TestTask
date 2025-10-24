using System.ComponentModel.DataAnnotations;

namespace M.Volovyk_TestTask.Models;

public class Todo
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime ExpiryDate { get; set; } = DateTime.UtcNow;

    [Range(0,100)]
    public int PercentComplete { get; set; } = 0;

    public bool IsDone { get; set; } = false;
}
