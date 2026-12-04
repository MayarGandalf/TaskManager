namespace TaskManager.Domain.Entities;

/// <summary>
/// Представляет учётную запись пользователя системы.
/// Содержит учётные данные и связи с проектами.
/// </summary>
public class User
{
    /// <summary>Уникальный идентификатор пользователя.</summary>
    public int Id { get; set; }

    /// <summary>Отображаемое имя пользователя.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Email пользователя (уникальный, приводится к нижнему регистру).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>BCrypt-хэш пароля. Пароль в открытом виде никогда не хранится.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Момент создания учётной записи (UTC).</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Коллекция проектов, принадлежащих пользователю.</summary>
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}