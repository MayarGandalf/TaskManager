using System;
using System.Windows;
using TaskManager.Business.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;

namespace TaskManager.UI.Views;

/// <summary>
/// Окно регистрации нового пользователя.
/// </summary>
public partial class RegisterWindow : Window
{
    private readonly RegisterViewModel _viewModel;

    /// <summary>Создаёт окно регистрации с сервисом аутентификации и логгером.</summary>
    public RegisterWindow(IAuthService authService, ErrorLogger errorLogger)
    {
        InitializeComponent();

        _viewModel = new RegisterViewModel(authService, errorLogger);
        DataContext = _viewModel;
    }

    /// <summary>Выполняет регистрацию по введённым данным.</summary>
    private async void RegisterButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        try
        {
            var result = await _viewModel.RegisterAsync(PasswordBox.Password, ConfirmPasswordBox.Password);

            if (!result.Success)
            {
                if (result.IsPasswordMismatch)
                {
                    MessageBox.Show(GetString("PasswordMismatch"), GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(result.Message ?? GetString("RegisterError"), GetString("RegisterError"), MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                return;
            }

            MessageBox.Show(GetString("RegistrationSuccess"), GetString("RegistrationCompleted"), MessageBoxButton.OK, MessageBoxImage.Information);

            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show($"{GetString("RegisterException")} {exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Закрывает окно регистрации без сохранения.</summary>
    private void BackButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        Close();
    }

    /// <summary>Возвращает локализованную строку по ключу ресурса.</summary>
    private static string GetString(string key)
    {
        return Application.Current.FindResource(key)?.ToString() ?? key;
    }
}