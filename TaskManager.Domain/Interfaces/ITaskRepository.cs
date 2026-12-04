using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

/// <summary>
/// Контракт репозитория для работы с задачами.
/// </summary>
public interface ITaskRepository
{
    /// <summary>Возвращает список задач указанного проекта.</summary>
    Task<List<TaskItem>> GetByProjectIdAsync(int projectId);

    /// <summary>Возвращает задачу по идентификатору, либо null.</summary>
    Task<TaskItem?> GetByIdAsync(int id);

    /// <summary>Добавляет новую задачу в хранилище.</summary>
    Task AddAsync(TaskItem task);

    /// <summary>Помечает задачу как изменённую.</summary>
    void Update(TaskItem task);

    /// <summary>Помечает задачу на удаление.</summary>
    void Delete(TaskItem task);

    /// <summary>Сохраняет все ожидающие изменения.</summary>
    Task SaveChangesAsync();
}