using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Business.DTOs;
using TaskManager.Business.Interfaces;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// ViewModel окна входа. Хранит email и состояние занятости,
/// выполняет вызов сервиса аутентификации.
/// </summary>
public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    /// <summary>Email, введённый пользователем.</summary>
    [ObservableProperty]
    private string email = string.Empty;

    /// <summary>Признак того, что запрос на вход уже выполняется.</summary>
    [ObservableProperty]
    private bool isBusy;

    /// <summary>Создаёт ViewModel с указанным сервисом аутентификации.</summary>
    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Выполняет вход с указанным паролем.</summary>
    /// <param name="password">Пароль в открытом виде.</param>
    /// <returns>Результат входа: успех, сообщение, Id и имя пользователя.</returns>
    /// <exception cref="InvalidOperationException">Если предыдущий вход ещё не завершился.</exception>
    public async Task<AuthResultDto> LoginAsync(string password)
    {
        if (IsBusy)
        {
            throw new InvalidOperationException("Выполняется вход. Подождите.");
        }

        try
        {
            IsBusy = true;

            return await _authService.LoginAsync(new LoginDto
            {
                Email = Email,
                Password = password
            });
        }
        finally
        {
            IsBusy = false;
        }
    }
}