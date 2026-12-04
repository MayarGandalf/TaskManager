using System;
using System.Windows;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;

namespace TaskManager.UI.Views;

/// <summary>
/// Диалог редактирования существующего проекта.
/// </summary>
public partial class EditProjectWindow : Window
{
    private readonly ProjectEditorViewModel _viewModel;
    private readonly ErrorLogger _errorLogger;

    /// <summary>Создаёт диалог для редактирования указанного проекта.</summary>
    public EditProjectWindow(Project project, IProjectRepository projectRepository, ErrorLogger errorLogger)
    {
        InitializeComponent();

        _errorLogger = errorLogger;
        _viewModel = new ProjectEditorViewModel(project, projectRepository, errorLogger);
        DataContext = _viewModel;

        Loaded += (_, _) => NameTextBox.Focus();
    }

    /// <summary>Возвращает локализованную строку по ключу ресурса.</summary>
    private static string GetText(string key)
    {
        return Application.Current.TryFindResource(key)?.ToString() ?? key;
    }

    /// <summary>Сохраняет изменения проекта и закрывает диалог при успехе.</summary>
    private async void SaveButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        try
        {
            var result = await _viewModel.SaveAsync();

            if (!result.Success)
            {
                if (result.IsValidationError)
                {
                    MessageBox.Show(this, GetText("EnterProjectName"), GetText("ProjectValidation"), MessageBoxButton.OK, MessageBoxImage.Warning);
                    NameTextBox.Focus();
                }
                else
                {
                    MessageBox.Show(this, $"{GetText("SaveProjectError")}\n\n{result.ErrorMessage}", GetText("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                }

                return;
            }

            MessageBox.Show(this, GetText(result.SuccessMessage ?? "ProjectSaved"), GetText("Success"), MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, "EditProjectWindow SaveButton_Click");

            MessageBox.Show(this, $"{GetText("SaveProjectError")}\n\n{exception.Message}", GetText("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Закрывает диалог без сохранения.</summary>
    private void CancelButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        DialogResult = false;
    }
}