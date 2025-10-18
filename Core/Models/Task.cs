using System.ComponentModel.DataAnnotations;

namespace ProjectPulse.Core.Models;

public class Task
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    public TaskStatus Status { get; set; } = TaskStatus.Backlog;
    
    public int Priority { get; set; } = 1; // 1-5, где 5 - высший приоритет
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public DateTime? DueDate { get; set; }
    
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    
    public int? SprintId { get; set; }
    public Sprint? Sprint { get; set; }
}

public enum TaskStatus
{
    Backlog,
    InProgress,
    Testing,
    Done
}
