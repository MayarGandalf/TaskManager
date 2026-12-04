using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

/// <summary>
/// Контракт репозитория для работы с проектами.
/// </summary>
public interface IProjectRepository
{
    /// <summary>Возвращает список проектов, принадлежащих пользователю.</summary>
    Task<List<Project>> GetByUserIdAsync(int userId);

    /// <summary>Возвращает проект по идентификатору, либо null.</summary>
    Task<Project?> GetByIdAsync(int id);

    /// <summary>Добавляет новый проект в хранилище.</summary>
    Task AddAsync(Project project);

    /// <summary>Помечает проект как изменённый.</summary>
    void Update(Project project);

    /// <summary>Помечает проект на удаление.</summary>
    void Delete(Project project);

    /// <summary>Сохраняет все ожидающие изменения.</summary>
    Task SaveChangesAsync();
}