using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// ViewModel диалога создания/редактирования задачи.
/// </summary>
public partial class TaskEditorViewModel : BaseViewModel
{
    private readonly Project _project;
    private readonly ITaskRepository _taskRepository;
    private readonly TaskItem? _existingTask;
    private readonly ErrorLogger _errorLogger;

    /// <summary>Название задачи.</summary>
    [ObservableProperty]
    private string taskTitle = string.Empty;

    /// <summary>Описание задачи.</summary>
    [ObservableProperty]
    private string taskDescription = string.Empty;

    /// <summary>Выбранный приоритет в виде строки (для ComboBox).</summary>
    [ObservableProperty]
    private string selectedPriority = "Medium";

    /// <summary>Выбранный статус в виде строки (для ComboBox).</summary>
    [ObservableProperty]
    private string selectedStatus = "Todo";

    /// <summary>Срок выполнения задачи (может быть null).</summary>
    [ObservableProperty]
    private DateTime? dueDate;

    /// <summary>Признак режима редактирования.</summary>
    public bool IsEditing => _existingTask != null;

    /// <summary>Создаёт ViewModel для создания (task == null) или редактирования задачи.</summary>
    public TaskEditorViewModel(Project project, ITaskRepository taskRepository, ErrorLogger errorLogger, TaskItem? task = null)
    {
        _project = project;
        _taskRepository = taskRepository;
        _errorLogger = errorLogger;
        _existingTask = task;

        if (_existingTask == null)
        {
            return;
        }

        TaskTitle = _existingTask.Title;
        TaskDescription = _existingTask.Description;
        SelectedPriority = _existingTask.Priority.ToString();
        SelectedStatus = _existingTask.Status.ToString();
        DueDate = _existingTask.DueDate;
    }

    /// <summary>Сохраняет задачу: создаёт новую или обновляет существующую.</summary>
    /// <returns>Результат сохранения: ключ сообщения или текст ошибки.</returns>
    public async Task<TaskEditorSaveResult> SaveAsync()
    {
        string title = TaskTitle.Trim();
        string description = TaskDescription.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            return TaskEditorSaveResult.Validation("EnterTaskTitle", focusTitle: true);
        }

        if (!Enum.TryParse(SelectedPriority, ignoreCase: false, out TaskPriority priority) ||
            !Enum.TryParse(SelectedStatus, ignoreCase: false, out TaskItemStatus status))
        {
            return TaskEditorSaveResult.Validation("SelectPriorityAndStatus");
        }

        try
        {
            DateTime? dueDateUtc = ConvertToUtc(DueDate);

            if (_existingTask == null)
            {
                var task = new TaskItem
                {
                    Title = title,
                    Description = description,
                    Priority = priority,
                    Status = status,
                    CreatedAt = DateTime.UtcNow,
                    DueDate = dueDateUtc,
                    ProjectId = _project.Id
                };

                await _taskRepository.AddAsync(task);
            }
            else
            {
                _existingTask.Title = title;
                _existingTask.Description = description;
                _existingTask.Priority = priority;
                _existingTask.Status = status;
                _existingTask.DueDate = dueDateUtc;

                _taskRepository.Update(_existingTask);
            }

            await _taskRepository.SaveChangesAsync();

            return TaskEditorSaveResult.Saved(_existingTask == null ? "TaskCreated" : "TaskSaved");
        }
        catch (Exception exception)
        {
            string operation = _existingTask == null ? "Creating task" : "Editing task";

            string context = $"{operation}. ProjectId: {_project.Id}";

            if (_existingTask != null)
            {
                context += $", TaskId: {_existingTask.Id}";
            }

            _errorLogger.LogError(exception, context);

            Exception deepestException = exception;

            while (deepestException.InnerException != null)
            {
                deepestException = deepestException.InnerException;
            }

            return TaskEditorSaveResult.Failed(deepestException.Message);
        }
    }

    /// <summary>Приводит дату к UTC, сохраняя значение, если тип уже UTC.</summary>
    private static DateTime? ConvertToUtc(DateTime? date)
    {
        if (!date.HasValue)
        {
            return null;
        }

        DateTime value = date.Value;

        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value
        };
    }
}

/// <summary>
/// Результат операции сохранения задачи.
/// </summary>
public sealed record TaskEditorSaveResult(bool Success, string? MessageKey = null, string? ErrorMessage = null, bool FocusTitle = false)
{
    /// <summary>Создаёт результат с ошибкой валидации.</summary>
    public static TaskEditorSaveResult Validation(string messageKey, bool focusTitle = false) => new(false, messageKey, null, focusTitle);

    /// <summary>Создаёт результат успешного сохранения.</summary>
    public static TaskEditorSaveResult Saved(string messageKey) => new(true, messageKey);

    /// <summary>Создаёт результат с ошибкой выполнения.</summary>
    public static TaskEditorSaveResult Failed(string errorMessage) => new(false, null, errorMessage);
}