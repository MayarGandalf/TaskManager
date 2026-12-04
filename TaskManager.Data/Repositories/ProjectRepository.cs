using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Data.Repositories;

/// <summary>
/// Реализация репозитория проектов на EF Core.
/// </summary>
public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    /// <summary>Создаёт репозиторий, использующий указанный контекст.</summary>
    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<List<Project>> GetByUserIdAsync(int userId)
    {
        return await _context.Projects
            .AsNoTracking()
            .Where(project => project.UserId == userId)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects.FirstOrDefaultAsync(project => project.Id == id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
    }

    /// <inheritdoc/>
    public void Update(Project project)
    {
        var trackedProject = _context.Projects.Local.FirstOrDefault(localProject => localProject.Id == project.Id);

        if (trackedProject == null)
        {
            _context.Projects.Attach(project);
            _context.Entry(project).State = EntityState.Modified;
        }
        else if (!ReferenceEquals(trackedProject, project))
        {
            _context.Entry(trackedProject).CurrentValues.SetValues(project);
            _context.Entry(trackedProject).State = EntityState.Modified;
        }
        else
        {
            _context.Entry(trackedProject).State = EntityState.Modified;
        }
    }

    /// <inheritdoc/>
    public void Delete(Project project)
    {
        var trackedProject = _context.Projects.Local.FirstOrDefault(localProject => localProject.Id == project.Id);

        if (trackedProject != null)
        {
            _context.Projects.Remove(trackedProject);
        }
        else
        {
            _context.Projects.Remove(project);
        }
    }

    /// <inheritdoc/>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}