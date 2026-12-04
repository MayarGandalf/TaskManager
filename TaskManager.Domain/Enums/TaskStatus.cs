namespace TaskManager.Domain.Enums;

/// <summary>
/// Статус задачи на Kanban-доске.
/// </summary>
public enum TaskItemStatus
{
    /// <summary>Задача ожидает выполнения.</summary>
    Todo = 0,

    /// <summary>Задача в работе.</summary>
    InProgress = 1,

    /// <summary>Задача на проверке.</summary>
    Review = 2,

    /// <summary>Задача завершена.</summary>
    Completed = 3,

    /// <summary>Задача отменена.</summary>
    Cancelled = 4
}