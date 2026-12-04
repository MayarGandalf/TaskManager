using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;

namespace TaskManager.Data;

/// <summary>
/// Контекст базы данных приложения Task Manager.
/// Хранит наборы сущностей и настройки их маппинга на таблицы.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>Создаёт контекст с указанными параметрами подключения.</summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>Набор пользователей.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Набор проектов.</summary>
    public DbSet<Project> Projects => Set<Project>();

    /// <summary>Набор задач.</summary>
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    /// <summary>Настраивает маппинг сущностей на таблицы, ограничения и связи.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(userEntity =>
        {
            userEntity.HasKey(user => user.Id);

            userEntity.Property(user => user.Username).IsRequired().HasMaxLength(50);

            userEntity.Property(user => user.Email).IsRequired().HasMaxLength(150);

            userEntity.HasIndex(user => user.Email).IsUnique();

            userEntity.Property(user => user.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Project>(projectEntity =>
        {
            projectEntity.HasKey(project => project.Id);

            projectEntity.Property(project => project.Name).IsRequired().HasMaxLength(100);

            projectEntity.Property(project => project.Description).HasMaxLength(1000);

            projectEntity.HasOne(project => project.User)
                .WithMany(user => user.Projects)
                .HasForeignKey(project => project.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskItem>(taskEntity =>
        {
            taskEntity.HasKey(task => task.Id);

            taskEntity.Property(task => task.Title).IsRequired().HasMaxLength(150);

            taskEntity.Property(task => task.Description).HasMaxLength(2000);

            taskEntity.Property(task => task.Status).HasConversion<string>();

            taskEntity.Property(task => task.Priority).HasConversion<string>();

            taskEntity.HasOne(task => task.Project)
                .WithMany(project => project.Tasks)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}