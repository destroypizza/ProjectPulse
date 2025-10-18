using System.ComponentModel.DataAnnotations;

namespace ProjectPulse.Core.Models;

public class Project
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    public List<Task> Tasks { get; set; } = new();
    
    public List<Sprint> Sprints { get; set; } = new();
}
