using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;

namespace TaskManager.UI.Views;

/// <summary>
/// Пользовательский элемент управления: Kanban-доска одного проекта.
/// Поддерживает drag-and-drop задач между колонками статусов.
/// </summary>
public partial class ProjectTasksView : UserControl
{
    private readonly Project _project;
    private readonly ITaskRepository _taskRepository;
    private readonly ProjectTasksViewModel _viewModel;
    private readonly ErrorLogger _errorLogger;

    private Point _dragStartPoint;
    private TaskItem? _draggedTask;
    private bool _isLanguageEventSubscribed;

    /// <summary>Создаёт доску для указанного проекта.</summary>
    public ProjectTasksView(Project project, ITaskRepository taskRepository, ErrorLogger errorLogger)
    {
        InitializeComponent();

        _project = project;
        _taskRepository = taskRepository;
        _errorLogger = errorLogger;

        _viewModel = new ProjectTasksViewModel(project, taskRepository);
        DataContext = _viewModel;

        TodoTasksList.ItemTemplate = (DataTemplate)Resources["TaskCardTemplate"];
        InProgressTasksList.ItemTemplate = (DataTemplate)Resources["TaskCardTemplate"];
        ReviewTasksList.ItemTemplate = (DataTemplate)Resources["TaskCardTemplate"];
        CompletedTasksList.ItemTemplate = (DataTemplate)Resources["TaskCardTemplate"];
        CancelledTasksList.ItemTemplate = (DataTemplate)Resources["TaskCardTemplate"];

        Loaded += ProjectTasksView_Loaded;
        Unloaded += ProjectTasksView_Unloaded;
    }

    /// <summary>Перезагружает задачи после смены языка.</summary>
    private async void OnLanguageChanged()
    {
        await LoadTasksAsync();
    }

    /// <summary>Подписывается на смену языка и загружает задачи при первом показе.</summary>
    private async void ProjectTasksView_Loaded(object sender, RoutedEventArgs eventArguments)
    {
        if (!_isLanguageEventSubscribed)
        {
            LocalizationService.LanguageChanged += OnLanguageChanged;
            _isLanguageEventSubscribed = true;
        }

        await LoadTasksAsync();
    }

    /// <summary>Отписывается от события смены языка при выгрузке.</summary>
    private void ProjectTasksView_Unloaded(object sender, RoutedEventArgs eventArguments)
    {
        if (_isLanguageEventSubscribed)
        {
            LocalizationService.LanguageChanged -= OnLanguageChanged;
            _isLanguageEventSubscribed = false;
        }
    }

    /// <summary>Загружает задачи проекта и обрабатывает ошибки.</summary>
    private async Task LoadTasksAsync()
    {
        try
        {
            await _viewModel.LoadTasksAsync();
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, $"Loading tasks. ProjectId: {_project.Id}");

            MessageBox.Show($"{GetString("LoadTasksError")}\n\n{exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Запоминает положение мыши при нажатии на карточку задачи.</summary>
    private void TaskCard_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs eventArguments)
    {
        if (sender is not FrameworkElement card || card.DataContext is not TaskItem task)
        {
            return;
        }

        // Не начинаем перетаскивание при нажатии на кнопки.
        if (FindParent<Button>(eventArguments.OriginalSource as DependencyObject) != null)
        {
            _draggedTask = null;
            return;
        }

        _dragStartPoint = eventArguments.GetPosition(null);
        _draggedTask = task;
    }

    /// <summary>Начинает перетаскивание после движения мыши на достаточное расстояние.</summary>
    private void TaskCard_PreviewMouseMove(object sender, MouseEventArgs eventArguments)
    {
        if (eventArguments.LeftButton != MouseButtonState.Pressed || _draggedTask == null || sender is not FrameworkElement card)
        {
            return;
        }

        Point currentPosition = eventArguments.GetPosition(null);

        double horizontalDifference = Math.Abs(currentPosition.X - _dragStartPoint.X);
        double verticalDifference = Math.Abs(currentPosition.Y - _dragStartPoint.Y);

        if (horizontalDifference < SystemParameters.MinimumHorizontalDragDistance &&
            verticalDifference < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        TaskItem draggedTask = _draggedTask;
        _draggedTask = null;

        DragDrop.DoDragDrop(card, draggedTask, DragDropEffects.Move);
    }

    /// <summary>Разрешает перетаскивание только в колонку с другим статусом.</summary>
    private void TaskColumn_DragOver(object sender, DragEventArgs eventArguments)
    {
        if (eventArguments.Data.GetData(typeof(TaskItem)) is TaskItem task &&
            task.ProjectId == _project.Id &&
            FindTargetColumn(sender as DependencyObject) is FrameworkElement column &&
            Enum.TryParse<TaskItemStatus>(column.Tag?.ToString(), out var targetStatus))
        {
            eventArguments.Effects = task.Status == targetStatus ? DragDropEffects.None : DragDropEffects.Move;
        }
        else
        {
            eventArguments.Effects = DragDropEffects.None;
        }

        eventArguments.Handled = true;
    }

    /// <summary>Сохраняет новый статус после отпускания карточки в колонке.</summary>
    private async void TaskColumn_Drop(object sender, DragEventArgs eventArguments)
    {
        if (eventArguments.Data.GetData(typeof(TaskItem)) is not TaskItem task ||
            task.ProjectId != _project.Id ||
            FindTargetColumn(sender as DependencyObject) is not FrameworkElement column ||
            !Enum.TryParse<TaskItemStatus>(column.Tag?.ToString(), out var newStatus))
        {
            return;
        }

        if (task.Status == newStatus)
        {
            return;
        }

        try
        {
            await _viewModel.ChangeTaskStatusAsync(task, newStatus);
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, $"Changing task status. TaskId: {task.Id}, ProjectId: {_project.Id}");

            MessageBox.Show($"{GetString("ChangeTaskStatusError")}\n\n{exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }

        eventArguments.Handled = true;
    }

    /// <summary>Находит родительскую колонку (Border с Tag — валидным статусом).</summary>
    private static DependencyObject? FindTargetColumn(DependencyObject? element)
    {
        while (element != null)
        {
            if (element is Border border && border.Tag is string statusTag && Enum.TryParse<TaskItemStatus>(statusTag, out _))
            {
                return border;
            }

            element = VisualTreeHelper.GetParent(element);
        }

        return null;
    }

    /// <summary>Ищет ближайшего родителя указанного типа в визуальном дереве.</summary>
    private static T? FindParent<T>(DependencyObject? child) where T : DependencyObject
    {
        while (child != null)
        {
            if (child is T result)
            {
                return result;
            }

            child = VisualTreeHelper.GetParent(child);
        }

        return null;
    }

    /// <summary>Открывает диалог создания новой задачи.</summary>
    private async void CreateTaskButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        var editorWindow = new TaskEditorWindow(_project, _taskRepository, _errorLogger)
        {
            Owner = Window.GetWindow(this)
        };

        if (editorWindow.ShowDialog() == true)
        {
            await LoadTasksAsync();
        }
    }

    /// <summary>Открывает диалог редактирования выбранной задачи.</summary>
    private async void EditTaskButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        if (sender is not Button button || button.DataContext is not TaskItem task)
        {
            return;
        }

        var editorWindow = new TaskEditorWindow(_project, _taskRepository, _errorLogger, task)
        {
            Owner = Window.GetWindow(this)
        };

        if (editorWindow.ShowDialog() == true)
        {
            await LoadTasksAsync();
        }
    }

    /// <summary>Удаляет задачу после подтверждения.</summary>
    private async void DeleteTaskButton_Click(object sender, RoutedEventArgs eventArguments)
    {
        if (sender is not Button button || button.DataContext is not TaskItem task)
        {
            return;
        }

        string confirmationMessage = string.Format(GetString("DeleteTaskConfirmation"), task.Title);

        var result = MessageBox.Show(confirmationMessage, GetString("DeleteTaskTitle"), MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _viewModel.DeleteTaskAsync(task);

            MessageBox.Show(GetString("TaskDeleted"), GetString("Success"), MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception exception)
        {
            _errorLogger.LogError(exception, $"Deleting task. TaskId: {task.Id}, ProjectId: {_project.Id}");

            MessageBox.Show($"{GetString("DeleteTaskError")}\n\n{exception.Message}", GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Возвращает локализованную строку по ключу ресурса.</summary>
    private static string GetString(string key)
    {
        return Application.Current.FindResource(key)?.ToString() ?? key;
    }
}