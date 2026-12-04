using System;
using System.Windows;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;

namespace TaskManager.UI.Views;

/// <summary>
/// Диалог создания нового проекта.
/// </summary>
public partial class CreateProjectWindow : Window
{
    private readonly ProjectEditorViewModel _viewModel;
    private readonly ErrorLogger _errorLogger;

    /// <summary>Создаёт диалог для указанного пользователя.</summary>
    public CreateProjectWindow(int userId, IProjectRepository projectRepository, ErrorLogger errorLogger)
    {
        InitializeComponent();

        _errorLogger = errorLogger;
        _viewModel = new ProjectEditorViewModel(userId, projectRepository, errorLogger);
        DataContext = _viewModel;

        Loaded += (_, _) => NameTextBox.Focus();
    }

    /// <summary>Сохраняет новый проект и закрывает диалог при успехе.</summary>
    private async void SaveButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        try
        {
            var result = await _viewModel.SaveAsync();

            if (!result.Success)
            {
                if (result.IsValidationError)
                {
                    MessageBox.Show("Введите название проекта.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NameTextBox.Focus();
                }
                else
                {
                    MessageBox.Show($"Не удалось создать проект.\n\n{result.ErrorMessage}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                return;
            }

            MessageBox.Show(result.SuccessMessage, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, "CreateProjectWindow SaveButton_Click");

            MessageBox.Show($"Не удалось создать проект.\n\n{exception.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Закрывает диалог без сохранения.</summary>
    private void CancelButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        DialogResult = false;
        Close();
    }
}