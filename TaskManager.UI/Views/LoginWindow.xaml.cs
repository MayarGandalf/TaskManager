using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;
using TaskManager.Business.Interfaces;

namespace TaskManager.UI.Views;

/// <summary>
/// Окно входа в систему. По успешному входу открывает главное окно,
/// по кнопке «Зарегистрироваться» — окно регистрации.
/// </summary>
public partial class LoginWindow : Window
{
    private readonly IServiceProvider _serviceProvider;
    private readonly LoginViewModel _viewModel;
    private readonly ErrorLogger _errorLogger;
    private bool _isInitializing = true;

    /// <summary>Создаёт окно входа с сервисами аутентификации и логгером.</summary>
    public LoginWindow(IAuthService authService, IServiceProvider serviceProvider, ErrorLogger errorLogger)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _errorLogger = errorLogger;
        _viewModel = new LoginViewModel(authService);
        DataContext = _viewModel;

        LanguageComboBox.SelectedIndex = LocalizationService.CurrentLanguage == "en" ? 1 : 0;

        _isInitializing = false;
    }

    /// <summary>Переключает язык интерфейса по выбору пользователя.</summary>
    private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs eventArguments)
    {
        if (_isInitializing ||
            LanguageComboBox.SelectedItem is not ComboBoxItem selectedItem ||
            selectedItem.Tag is not string languageCode)
        {
            return;
        }

        LocalizationService.SetLanguage(languageCode);
    }

    /// <summary>Выполняет вход по введённым email и паролю.</summary>
    private async void LoginButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        try
        {
            var result = await _viewModel.LoginAsync(PasswordBox.Password);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, GetString("LoginError"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (result.UserId == null)
            {
                MessageBox.Show(GetString("UserIdError"), GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var projectRepository = _serviceProvider.GetRequiredService<IProjectRepository>();
            var taskRepository = _serviceProvider.GetRequiredService<ITaskRepository>();

            var mainWindow = new MainWindow(result.UserId.Value, result.Username ?? "User", projectRepository, taskRepository, _errorLogger);

            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Close();
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, "User login");

            MessageBox.Show($"{GetString("LoginException")}\n\n{exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Открывает окно регистрации, временно скрывая окно входа.</summary>
    private void RegisterButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        var registerWindow = new RegisterWindow(_serviceProvider.GetRequiredService<IAuthService>(), _errorLogger)
        {
            Owner = this
        };

        Hide();
        registerWindow.ShowDialog();
        Show();
    }

    /// <summary>Возвращает локализованную строку по ключу ресурса.</summary>
    private static string GetString(string key)
    {
        return Application.Current.FindResource(key)?.ToString() ?? key;
    }
}