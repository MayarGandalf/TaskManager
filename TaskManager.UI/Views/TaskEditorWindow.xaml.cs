
using System;
using System.Windows;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;

namespace TaskManager.UI.Views;

public partial class TaskEditorWindow : Window
{
    private readonly TaskItem? _existingTask;
    private readonly TaskEditorViewModel _viewModel;

    public TaskEditorWindow(Project project, ITaskRepository taskRepository, ErrorLogger errorLogger, TaskItem? task = null)
    {
        InitializeComponent();
        _existingTask = task;
        _viewModel = new TaskEditorViewModel(project, taskRepository, errorLogger, task);
        DataContext = _viewModel;
        UpdateLocalizedTexts();
        LocalizationService.LanguageChanged += OnLanguageChanged;

        Closed += (_, _) =>
        {
            LocalizationService.LanguageChanged -= OnLanguageChanged;
        };

        Loaded += (_, _) => TitleTextBox.Focus();
    }

    private void OnLanguageChanged()
    {
        UpdateLocalizedTexts();
    }

    private void UpdateLocalizedTexts()
    {
        if (_existingTask == null)
        {
            WindowTitleTextBlock.Text = GetString("NewTask");
            SaveButton.Content = GetString("Create");
        }
        else
        {
            WindowTitleTextBlock.Text = GetString("EditTaskTitle");
            SaveButton.Content = GetString("Save");
        }
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        SaveButton.IsEnabled = false;
        try
        {
            TaskEditorSaveResult result = await _viewModel.SaveAsync();

            if (!result.Success)
            {
                if (result.ErrorMessage != null)
                {
                    MessageBox.Show($"{GetString("SaveTaskError")}\n\n" + $"{GetString("Reason")}: {result.ErrorMessage}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show( GetString(result.MessageKey ?? "Validation"), GetString("Validation"), MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                if (result.FocusTitle)
                    TitleTextBox.Focus();

                return;
            }

            MessageBox.Show(GetString(result.MessageKey ?? "Success"), GetString("Success"), MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
        finally
        {
            if (IsLoaded)
                SaveButton.IsEnabled = true;
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private static string GetString(string key)
    {
        return Application.Current.FindResource(key)?.ToString() ?? key;
    }
}
