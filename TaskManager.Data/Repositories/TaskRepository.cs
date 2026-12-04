using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Data.Repositories;

/// <summary>
/// Реализация репозитория задач на EF Core.
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    /// <summary>Создаёт репозиторий, использующий указанный контекст.</summary>
    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(task => task.Id == id);
    }

    /// <inheritdoc/>
    public async Task<List<TaskItem>> GetByProjectIdAsync(int projectId)
    {
        return await _context.Tasks
            .AsNoTracking()
            .Where(task => task.ProjectId == projectId)
            .OrderByDescending(task => task.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task AddAsync(TaskItem task)
    {
        await _context.Tasks.AddAsync(task);
    }

    /// <inheritdoc/>
    public void Update(TaskItem task)
    {
        var trackedTask = _context.Tasks.Local.FirstOrDefault(localTask => localTask.Id == task.Id);

        if (trackedTask == null)
        {
            _context.Tasks.Attach(task);
            _context.Entry(task).State = EntityState.Modified;
        }
        else if (!ReferenceEquals(trackedTask, task))
        {
            _context.Entry(trackedTask).CurrentValues.SetValues(task);
            _context.Entry(trackedTask).State = EntityState.Modified;
        }
        else
        {
            _context.Entry(trackedTask).State = EntityState.Modified;
        }
    }

    /// <inheritdoc/>
    public void Delete(TaskItem task)
    {
        var trackedTask = _context.Tasks.Local.FirstOrDefault(localTask => localTask.Id == task.Id);

        if (trackedTask != null)
        {
            _context.Tasks.Remove(trackedTask);
        }
        else
        {
            _context.Tasks.Remove(task);
        }
    }

    /// <inheritdoc/>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}