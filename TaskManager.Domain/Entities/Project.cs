namespace TaskManager.Domain.Entities;

/// <summary>
/// Представляет проект пользователя, объединяющий набор задач.
/// </summary>
public class Project
{
    /// <summary>Уникальный идентификатор проекта.</summary>
    public int Id { get; set; }

    /// <summary>Название проекта.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание проекта.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Момент создания проекта (UTC).</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Идентификатор владельца проекта.</summary>
    public int UserId { get; set; }

    /// <summary>Навигационное свойство владельца проекта.</summary>
    public User User { get; set; } = null!;

    /// <summary>Коллекция задач проекта.</summary>
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}