using Microsoft.EntityFrameworkCore;
using ProjectPulse.Core.Data;
using ProjectPulse.Core.Models;

namespace ProjectPulse.Core.Services;

public class DatabaseService
{
    private readonly ProjectPulseContext _context;

    public DatabaseService()
    {
        _context = new ProjectPulseContext();
    }

    // Task operations
    public async Task<List<Task>> GetAllTasksAsync()
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Sprint)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Task>> GetTasksByStatusAsync(TaskStatus status)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Sprint)
            .Where(t => t.Status == status)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Task?> GetTaskByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Sprint)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Task> CreateTaskAsync(Task task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<Task> UpdateTaskAsync(Task task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task DeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateTaskStatusAsync(int taskId, TaskStatus newStatus)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task != null)
        {
            task.Status = newStatus;
            await _context.SaveChangesAsync();
        }
    }

    // Project operations
    public async Task<List<Project>> GetAllProjectsAsync()
    {
        return await _context.Projects
            .Include(p => p.Tasks)
            .Include(p => p.Sprints)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    // Sprint operations
    public async Task<List<Sprint>> GetAllSprintsAsync()
    {
        return await _context.Sprints
            .Include(s => s.Project)
            .Include(s => s.Tasks)
            .OrderBy(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<Sprint> CreateSprintAsync(Sprint sprint)
    {
        _context.Sprints.Add(sprint);
        await _context.SaveChangesAsync();
        return sprint;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
