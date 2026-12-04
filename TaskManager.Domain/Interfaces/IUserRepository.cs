using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

/// <summary>
/// Контракт репозитория для работы с пользователями.
/// </summary>
public interface IUserRepository
{
    /// <summary>Возвращает пользователя по идентификатору, либо null.</summary>
    Task<User?> GetByIdAsync(int id);

    /// <summary>Возвращает пользователя по email, либо null.</summary>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>Проверяет, существует ли пользователь с указанным email.</summary>
    Task<bool> ExistsByEmailAsync(string email);

    /// <summary>Добавляет нового пользователя в хранилище.</summary>
    Task AddAsync(User user);

    /// <summary>Сохраняет все ожидающие изменения.</summary>
    Task SaveChangesAsync();
}