using System;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TaskManager.Data;
using TaskManager.Data.Repositories;
using TaskManager.Domain.Interfaces;
using TaskManager.Business.Interfaces;
using TaskManager.Business.Services;
using TaskManager.UI.Views;
using TaskManager.UI.Services;

namespace TaskManager.UI;

/// <summary>
/// Точка входа WPF-приложения. Настраивает DI-контейнер,
/// инициализирует локализацию и открывает окно входа.
/// </summary>
public partial class App : Application
{
    /// <summary>Корневой провайдер сервисов, создаваемый при запуске.</summary>
    private ServiceProvider? _serviceProvider;

    /// <summary>Долгоживущая область Scoped-сервисов на всё время работы приложения.</summary>
    private IServiceScope? _applicationScope;

    /// <summary>Настраивает конфигурацию, DI-контейнер и показывает окно входа.</summary>
    protected override void OnStartup(StartupEventArgs startupArguments)
    {
        base.OnStartup(startupArguments);

        // Устанавливаем русский язык при запуске.
        LocalizationService.SetLanguage("ru");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

        // Репозитории
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        // Бизнес-сервисы
        services.AddScoped<IAuthService, AuthService>();

        // Логирование
        services.AddSingleton<ErrorLogger>();

        // Окна
        services.AddTransient<LoginWindow>();

        // Создаём корневой DI-контейнер.
        _serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });

        // Создаём область, в которой будут жить Scoped-сервисы.
        _applicationScope = _serviceProvider.CreateScope();

        // Получаем окно авторизации из созданной области.
        var loginWindow = _applicationScope.ServiceProvider.GetRequiredService<LoginWindow>();

        MainWindow = loginWindow;

        loginWindow.Show();
    }

    /// <summary>Освобождает область Scoped-сервисов и корневой провайдер при выходе.</summary>
    protected override void OnExit(ExitEventArgs exitArguments)
    {
        // Сначала освобождаем область Scoped-сервисов.
        _applicationScope?.Dispose();

        // Затем освобождаем корневой контейнер.
        _serviceProvider?.Dispose();

        base.OnExit(exitArguments);
    }
}