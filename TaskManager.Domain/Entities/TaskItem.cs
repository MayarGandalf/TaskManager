using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Представляет задачу внутри проекта.
/// </summary>
public class TaskItem
{
    /// <summary>Уникальный идентификатор задачи.</summary>
    public int Id { get; set; }

    /// <summary>Краткое название задачи.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Подробное описание задачи.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Текущий статус задачи на Kanban-доске.</summary>
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;

    /// <summary>Приоритет задачи.</summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    /// <summary>Момент создания задачи (UTC).</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Планируемый срок выполнения задачи (UTC), либо null.</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Идентификатор проекта, к которому относится задача.</summary>
    public int ProjectId { get; set; }

    /// <summary>Навигационное свойство родительского проекта.</summary>
    public Project Project { get; set; } = null!;
}