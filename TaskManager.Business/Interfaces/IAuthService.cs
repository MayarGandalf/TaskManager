using TaskManager.Business.DTOs;

namespace TaskManager.Business.Interfaces;

/// <summary>
/// Контракт сервиса аутентификации.
/// </summary>
public interface IAuthService
{
    /// <summary>Регистрирует нового пользователя.</summary>
    Task<AuthResultDto> RegisterAsync(RegisterDto dto);

    /// <summary>Проверяет учётные данные и выполняет вход.</summary>
    Task<AuthResultDto> LoginAsync(LoginDto dto);
}