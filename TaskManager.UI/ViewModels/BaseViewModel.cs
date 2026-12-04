using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskManager.UI.ViewModels;

/// <summary>
/// Базовый класс для всех ViewModel приложения.
/// Наследует <see cref="ObservableObject"/> и даёт доступ к INotifyPropertyChanged.
/// </summary>
public abstract class BaseViewModel : ObservableObject
{
}