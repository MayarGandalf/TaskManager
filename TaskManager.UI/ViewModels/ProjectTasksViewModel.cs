using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// ViewModel Kanban-доски одного проекта. Держит пять коллекций задач по статусам,
/// счётчики для заголовков колонок и операции смены статуса/удаления.
/// </summary>
public partial class ProjectTasksViewModel : BaseViewModel
{
    private readonly ITaskRepository _taskRepository;

    /// <summary>Проект, к которому относится доска.</summary>
    public Project Project { get; }

    /// <summary>Задачи в колонке «К выполнению».</summary>
    [ObservableProperty]
    private ObservableCollection<TaskItem> todoTasks = new();

    /// <summary>Задачи в колонке «В работе».</summary>
    [ObservableProperty]
    private ObservableCollection<TaskItem> inProgressTasks = new();

    /// <summary>Задачи в колонке «На проверке».</summary>
    [ObservableProperty]
    private ObservableCollection<TaskItem> reviewTasks = new();

    /// <summary>Задачи в колонке «Завершено».</summary>
    [ObservableProperty]
    private ObservableCollection<TaskItem> completedTasks = new();

    /// <summary>Задачи в колонке «Отменено».</summary>
    [ObservableProperty]
    private ObservableCollection<TaskItem> cancelledTasks = new();

    /// <summary>Количество задач в колонке «К выполнению».</summary>
    [ObservableProperty]
    private int todoCount;

    /// <summary>Количество задач в колонке «В работе».</summary>
    [ObservableProperty]
    private int inProgressCount;

    /// <summary>Количество задач в колонке «На проверке».</summary>
    [ObservableProperty]
    private int reviewCount;

    /// <summary>Количество задач в колонке «Завершено».</summary>
    [ObservableProperty]
    private int completedCount;

    /// <summary>Количество задач в колонке «Отменено».</summary>
    [ObservableProperty]
    private int cancelledCount;

    /// <summary>Создаёт ViewModel для указанного проекта.</summary>
    public ProjectTasksViewModel(Project project, ITaskRepository taskRepository)
    {
        Project = project;
        _taskRepository = taskRepository;
    }

    /// <summary>Загружает задачи проекта и распределяет их по колонкам.</summary>
    public async Task LoadTasksAsync()
    {
        var tasks = await _taskRepository.GetByProjectIdAsync(Project.Id);

        TodoTasks = new ObservableCollection<TaskItem>(tasks.Where(task => task.Status == TaskItemStatus.Todo));
        InProgressTasks = new ObservableCollection<TaskItem>(tasks.Where(task => task.Status == TaskItemStatus.InProgress));
        ReviewTasks = new ObservableCollection<TaskItem>(tasks.Where(task => task.Status == TaskItemStatus.Review));
        CompletedTasks = new ObservableCollection<TaskItem>(tasks.Where(task => task.Status == TaskItemStatus.Completed));
        CancelledTasks = new ObservableCollection<TaskItem>(tasks.Where(task => task.Status == TaskItemStatus.Cancelled));

        TodoCount = TodoTasks.Count;
        InProgressCount = InProgressTasks.Count;
        ReviewCount = ReviewTasks.Count;
        CompletedCount = CompletedTasks.Count;
        CancelledCount = CancelledTasks.Count;
    }

    /// <summary>Меняет статус задачи и сохраняет изменение в БД.</summary>
    /// <param name="task">Задача, которую нужно изменить.</param>
    /// <param name="newStatus">Новый статус задачи.</param>
    public async Task ChangeTaskStatusAsync(TaskItem task, TaskItemStatus newStatus)
    {
        if (task.ProjectId != Project.Id)
        {
            return;
        }

        TaskItemStatus oldStatus = task.Status;

        if (oldStatus == newStatus)
        {
            return;
        }

        try
        {
            task.Status = newStatus;

            _taskRepository.Update(task);
            await _taskRepository.SaveChangesAsync();

            await LoadTasksAsync();
        }
        catch
        {
            task.Status = oldStatus;
            await LoadTasksAsync();
            throw;
        }
    }

    /// <summary>Удаляет задачу и перезагружает список.</summary>
    /// <param name="task">Задача, которую нужно удалить.</param>
    public async Task DeleteTaskAsync(TaskItem task)
    {
        if (task.ProjectId != Project.Id)
        {
            return;
        }

        _taskRepository.Delete(task);
        await _taskRepository.SaveChangesAsync();

        await LoadTasksAsync();
    }
}