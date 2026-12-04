namespace TaskManager.Business.DTOs;

/// <summary>
/// DTO с данными для регистрации нового пользователя.
/// </summary>
public class RegisterDto
{
    /// <summary>Имя пользователя.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Email пользователя.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Пароль в открытом виде.</summary>
    public string Password { get; set; } = string.Empty;
}