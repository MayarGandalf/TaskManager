namespace TaskManager.Business.DTOs;

/// <summary>
/// Результат операции аутентификации или регистрации.
/// </summary>
public class AuthResultDto
{
    /// <summary>Признак успеха операции.</summary>
    public bool Success { get; set; }

    /// <summary>Сообщение для пользователя (успех или причина ошибки).</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Идентификатор пользователя при успехе, иначе null.</summary>
    public int? UserId { get; set; }

    /// <summary>Имя пользователя при успехе, иначе null.</summary>
    public string? Username { get; set; }
}