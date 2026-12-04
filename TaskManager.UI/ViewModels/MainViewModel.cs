using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// ViewModel главного окна: загружает и удаляет проекты пользователя,
/// управляет видимостью пустого состояния.
/// </summary>
public partial class MainViewModel : BaseViewModel
{
    private readonly int _userId;
    private readonly IProjectRepository _projectRepository;

    /// <summary>Коллекция проектов пользователя.</summary>
    [ObservableProperty]
    private ObservableCollection<Project> projects = new();

    /// <summary>Видимость блока «нет проектов».</summary>
    [ObservableProperty]
    private Visibility emptyStateVisibility = Visibility.Visible;

    /// <summary>Видимость списка проектов.</summary>
    [ObservableProperty]
    private Visibility projectsVisibility = Visibility.Collapsed;

    /// <summary>Признак выполнения асинхронной операции.</summary>
    [ObservableProperty]
    private bool isBusy;

    /// <summary>Создаёт ViewModel для указанного пользователя.</summary>
    public MainViewModel(int userId, IProjectRepository projectRepository)
    {
        _userId = userId;
        _projectRepository = projectRepository;
    }

    /// <summary>Загружает проекты пользователя из репозитория.</summary>
    [RelayCommand]
    public async Task LoadProjectsAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            var loadedProjects = await _projectRepository.GetByUserIdAsync(_userId);

            Projects.Clear();

            foreach (var project in loadedProjects)
            {
                Projects.Add(project);
            }

            UpdateProjectsVisibility();
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Удаляет указанный проект и обновляет список.</summary>
    /// <exception cref="ArgumentNullException">Если project равен null.</exception>
    /// <exception cref="InvalidOperationException">Если уже идёт другая операция.</exception>
    public async Task DeleteProjectAsync(Project project)
    {
        if (project == null)
        {
            throw new ArgumentNullException(nameof(project));
        }

        if (IsBusy)
        {
            throw new InvalidOperationException("Дождитесь завершения текущей операции.");
        }

        try
        {
            IsBusy = true;

            _projectRepository.Delete(project);

            await _projectRepository.SaveChangesAsync();

            Projects.Remove(project);

            UpdateProjectsVisibility();
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Обновляет видимость пустого состояния и списка проектов.</summary>
    private void UpdateProjectsVisibility()
    {
        bool hasProjects = Projects.Count > 0;

        EmptyStateVisibility = hasProjects ? Visibility.Collapsed : Visibility.Visible;
        ProjectsVisibility = hasProjects ? Visibility.Visible : Visibility.Collapsed;
    }
}