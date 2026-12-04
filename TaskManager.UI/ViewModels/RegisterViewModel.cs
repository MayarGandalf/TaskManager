using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Business.DTOs;
using TaskManager.Business.Interfaces;
using TaskManager.UI.Services;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// ViewModel окна регистрации. Хранит имя, email и состояние занятости,
/// выполняет вызов сервиса аутентификации.
/// </summary>
public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly ErrorLogger _errorLogger;

    /// <summary>Имя пользователя, введённое при регистрации.</summary>
    [ObservableProperty]
    private string username = string.Empty;

    /// <summary>Email, введённый при регистрации.</summary>
    [ObservableProperty]
    private string email = string.Empty;

    /// <summary>Признак того, что запрос на регистрацию уже выполняется.</summary>
    [ObservableProperty]
    private bool isBusy;

    /// <summary>Создаёт ViewModel с указанным сервисом аутентификации и логгером.</summary>
    public RegisterViewModel(IAuthService authService, ErrorLogger errorLogger)
    {
        _authService = authService;
        _errorLogger = errorLogger;
    }

    /// <summary>Выполняет регистрацию с проверкой совпадения паролей.</summary>
    /// <param name="password">Пароль в открытом виде.</param>
    /// <param name="confirmPassword">Повтор пароля для проверки.</param>
    /// <returns>Результат регистрации: успех, флаг несовпадения паролей, сообщение.</returns>
    public async Task<RegisterViewModelResult> RegisterAsync(string password, string confirmPassword)
    {
        if (IsBusy)
        {
            return RegisterViewModelResult.Failed("Выполняется регистрация. Подождите.");
        }

        if (password != confirmPassword)
        {
            return RegisterViewModelResult.PasswordMismatch();
        }

        try
        {
            IsBusy = true;

            var result = await _authService.RegisterAsync(new RegisterDto
            {
                Username = Username,
                Email = Email,
                Password = password
            });

            return result.Success
                ? RegisterViewModelResult.Registered()
                : RegisterViewModelResult.Failed(result.Message);
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, $"User registration. Email: {Email}");
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }
}

/// <summary>
/// Результат операции регистрации.
/// </summary>
public sealed record RegisterViewModelResult(bool Success, bool IsPasswordMismatch = false, string? Message = null)
{
    /// <summary>Создаёт результат «пароли не совпадают».</summary>
    public static RegisterViewModelResult PasswordMismatch() => new(false, IsPasswordMismatch: true);

    /// <summary>Создаёт результат успешной регистрации.</summary>
    public static RegisterViewModelResult Registered() => new(true);

    /// <summary>Создаёт результат с сообщением об ошибке.</summary>
    public static RegisterViewModelResult Failed(string message) => new(false, Message: message);
}