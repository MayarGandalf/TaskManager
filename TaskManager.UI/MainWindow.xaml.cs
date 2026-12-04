using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MahApps.Metro.Controls;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;
using TaskManager.UI.Views;

namespace TaskManager.UI;

/// <summary>
/// Главное окно приложения: список проектов пользователя,
/// открытие вкладок проектов, удаление проектов.
/// </summary>
public partial class MainWindow : MetroWindow
{
    private readonly int _userId;
    private readonly string _username;

    private readonly IProjectRepository _projectRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly ErrorLogger _errorLogger;

    private readonly MainViewModel _viewModel;

    /// <summary>Открытые вкладки проектов: ключ — Id проекта.</summary>
    private readonly Dictionary<int, TabItem> _projectTabs = new();

    private bool _isInitializing = true;

    /// <summary>Создаёт главное окно для указанного пользователя.</summary>
    public MainWindow(int userId, string username, IProjectRepository projectRepository, ITaskRepository taskRepository, ErrorLogger errorLogger)
    {
        InitializeComponent();

        _userId = userId;
        _username = username;
        _projectRepository = projectRepository;
        _taskRepository = taskRepository;
        _errorLogger = errorLogger;
        _viewModel = new MainViewModel(_userId, _projectRepository);

        DataContext = _viewModel;

        LanguageComboBox.SelectedIndex = LocalizationService.CurrentLanguage == "en" ? 1 : 0;
        UpdateWelcomeText();

        _isInitializing = false;

        Loaded += MainWindow_Loaded;
    }

    /// <summary>Загружает проекты пользователя при открытии окна.</summary>
    private async void MainWindow_Loaded(object sender, RoutedEventArgs eventArguments)
    {
        await LoadProjectsAsync();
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
        UpdateWelcomeText();
    }

    /// <summary>Обновляет приветствие в шапке главной страницы.</summary>
    private void UpdateWelcomeText()
    {
        WelcomeTextBlock.Text = string.Format(GetString("WelcomeUser"), _username);
    }

    /// <summary>Загружает проекты и обрабатывает возможные ошибки.</summary>
    private async Task LoadProjectsAsync()
    {
        try
        {
            await _viewModel.LoadProjectsAsync();
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, "Loading projects");

            MessageBox.Show($"{GetString("LoadProjectsError")}\n\n{exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Открывает диалог создания нового проекта.</summary>
    private async void CreateProjectButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        var createWindow = new CreateProjectWindow(_userId, _projectRepository, _errorLogger)
        {
            Owner = this
        };

        if (createWindow.ShowDialog() == true)
        {
            await LoadProjectsAsync();
        }
    }

    /// <summary>Открывает диалог редактирования выбранного проекта.</summary>
    private async void EditProjectButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        if (sender is not Button button || button.DataContext is not Project project)
        {
            return;
        }

        var editWindow = new EditProjectWindow(project, _projectRepository, _errorLogger)
        {
            Owner = this
        };

        if (editWindow.ShowDialog() == true)
        {
            await LoadProjectsAsync();
        }
    }

    /// <summary>Удаляет проект после подтверждения и закрывает его вкладку, если она открыта.</summary>
    private async void DeleteProjectButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        if (sender is not Button button || button.DataContext is not Project project)
        {
            return;
        }

        string confirmationMessage = string.Format(GetString("DeleteProjectConfirmation"), project.Name);

        var result = MessageBox.Show(confirmationMessage, GetString("DeleteProjectTitle"), MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _viewModel.DeleteProjectAsync(project);

            CloseProjectTab(project.Id);

            MessageBox.Show(GetString("ProjectDeleted"), GetString("Success"), MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, $"Deleting project. ProjectId: {project.Id}");

            MessageBox.Show($"{GetString("DeleteProjectError")}\n\n{exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Открывает проект по двойному щелчку на карточке (не по кнопкам).</summary>
    private void ProjectsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs eventArguments)
    {
        if (ProjectsListBox.SelectedItem is not Project project)
        {
            return;
        }

        // Не открываем проект при двойном щелчке по кнопкам карточки.
        DependencyObject? currentElement = eventArguments.OriginalSource as DependencyObject;

        while (currentElement != null && currentElement != ProjectsListBox)
        {
            if (currentElement is Button)
            {
                return;
            }

            currentElement = VisualTreeHelper.GetParent(currentElement);
        }

        OpenProjectTab(project);
    }

    /// <summary>Открывает вкладку проекта или переключается на уже открытую.</summary>
    private void OpenProjectTab(Project project)
    {
        if (_projectTabs.TryGetValue(project.Id, out var existingTab))
        {
            MainTabControl.SelectedItem = existingTab;
            return;
        }

        var projectView = new ProjectTasksView(project, _taskRepository, _errorLogger);

        var closeButton = new Button
        {
            Content = "×",
            Tag = project.Id,
            Padding = new Thickness(5, 0, 5, 0),
            Margin = new Thickness(8, 0, 0, 0),
            Background = Brushes.Transparent,
            Foreground = new SolidColorBrush(Color.FromRgb(120, 130, 145)),
            BorderThickness = new Thickness(0),
            FontSize = 17,
            FontWeight = FontWeights.Bold,
            Cursor = Cursors.Hand
        };

        closeButton.SetResourceReference(FrameworkElement.ToolTipProperty, "CloseTab");
        closeButton.Click += CloseProjectTabButton_Click;

        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Center
        };

        header.Children.Add(new TextBlock
        {
            Text = project.Name,
            VerticalAlignment = VerticalAlignment.Center
        });

        header.Children.Add(closeButton);

        var tab = new TabItem
        {
            Header = header,
            Content = projectView,
            Tag = project.Id
        };

        _projectTabs.Add(project.Id, tab);

        MainTabControl.Items.Add(tab);
        MainTabControl.SelectedItem = tab;
    }

    /// <summary>Обрабатывает нажатие на крестик во вкладке проекта.</summary>
    private void CloseProjectTabButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        if (sender is Button button && button.Tag is int projectId)
        {
            CloseProjectTab(projectId);
        }

        eventArguments.Handled = true;
    }

    /// <summary>Закрывает вкладку проекта по Id.</summary>
    private void CloseProjectTab(int projectId)
    {
        if (!_projectTabs.TryGetValue(projectId, out var tab))
        {
            return;
        }

        MainTabControl.Items.Remove(tab);
        _projectTabs.Remove(projectId);
    }

    /// <summary>Возвращает локализованную строку по ключу ресурса.</summary>
    private static string GetString(string key)
    {
        return Application.Current.FindResource(key)?.ToString() ?? key;
    }
}