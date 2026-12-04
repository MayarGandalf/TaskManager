namespace TaskManager.Business.DTOs;

/// <summary>
/// DTO с учётными данными для входа пользователя.
/// </summary>
public class LoginDto
{
    /// <summary>Email пользователя.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Пароль в открытом виде.</summary>
    public string Password { get; set; } = string.Empty;
}