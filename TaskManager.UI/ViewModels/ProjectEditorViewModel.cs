using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// ViewModel диалога создания/редактирования проекта.
/// </summary>
public partial class ProjectEditorViewModel : BaseViewModel
{
    private readonly int _userId;
    private readonly Project? _existingProject;
    private readonly IProjectRepository _projectRepository;
    private readonly ErrorLogger _errorLogger;

    /// <summary>Название проекта (вводится пользователем).</summary>
    [ObservableProperty]
    private string projectName = string.Empty;

    /// <summary>Описание проекта (вводится пользователем).</summary>
    [ObservableProperty]
    private string projectDescription = string.Empty;

    /// <summary>Признак режима редактирования (true — редактирование существующего проекта).</summary>
    public bool IsEditing => _existingProject != null;

    /// <summary>Создаёт ViewModel для создания нового проекта.</summary>
    public ProjectEditorViewModel(int userId, IProjectRepository projectRepository, ErrorLogger errorLogger)
    {
        _userId = userId;
        _projectRepository = projectRepository;
        _errorLogger = errorLogger;
    }

    /// <summary>Создаёт ViewModel для редактирования существующего проекта.</summary>
    public ProjectEditorViewModel(Project project, IProjectRepository projectRepository, ErrorLogger errorLogger)
    {
        _existingProject = project;
        _userId = project.UserId;
        _projectRepository = projectRepository;
        _errorLogger = errorLogger;

        ProjectName = project.Name;
        ProjectDescription = project.Description;
    }

    /// <summary>Сохраняет проект: создаёт новый или обновляет существующий.</summary>
    /// <returns>Результат сохранения: успех/валидация/ошибка и сообщение.</returns>
    public async Task<ProjectEditorSaveResult> SaveAsync()
    {
        string name = ProjectName.Trim();
        string description = ProjectDescription.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            return ProjectEditorSaveResult.Validation();
        }

        try
        {
            if (_existingProject == null)
            {
                var project = new Project
                {
                    Name = name,
                    Description = description,
                    CreatedAt = DateTime.UtcNow,
                    UserId = _userId
                };

                await _projectRepository.AddAsync(project);
                await _projectRepository.SaveChangesAsync();

                return ProjectEditorSaveResult.Saved("Проект успешно создан!");
            }

            _existingProject.Name = name;
            _existingProject.Description = description;

            _projectRepository.Update(_existingProject);
            await _projectRepository.SaveChangesAsync();

            return ProjectEditorSaveResult.Saved("ProjectSaved");
        }
        catch (Exception exception)
        {
            string context = _existingProject == null
                ? $"Creating project. UserId: {_userId}"
                : $"Updating project. ProjectId: {_existingProject.Id}";

            _errorLogger.LogError(exception, context);

            Exception deepestException = exception;

            while (deepestException.InnerException != null)
            {
                deepestException = deepestException.InnerException;
            }

            return ProjectEditorSaveResult.Failed(deepestException.Message);
        }
    }
}

/// <summary>
/// Результат операции сохранения проекта.
/// </summary>
public sealed record ProjectEditorSaveResult(bool Success, bool IsValidationError = false, string? SuccessMessage = null, string? ErrorMessage = null)
{
    /// <summary>Создаёт результат с ошибкой валидации.</summary>
    public static ProjectEditorSaveResult Validation() => new(false, IsValidationError: true);

    /// <summary>Создаёт результат успешного сохранения.</summary>
    public static ProjectEditorSaveResult Saved(string successMessage) => new(true, SuccessMessage: successMessage);

    /// <summary>Создаёт результат с ошибкой выполнения.</summary>
    public static ProjectEditorSaveResult Failed(string errorMessage) => new(false, ErrorMessage: errorMessage);
}