using System;
using System.Windows;

namespace TaskManager.UI.Services;

/// <summary>
/// Сервис локализации: подменяет словарь строк и уведомляет подписчиков
/// о смене языка через событие <see cref="LanguageChanged"/>.
/// </summary>
public static class LocalizationService
{
    /// <summary>Текущий словарь строк, добавленный в ресурсы приложения.</summary>
    private static ResourceDictionary? _currentDictionary;

    /// <summary>Код текущего языка ("ru" или "en").</summary>
    public static string CurrentLanguage { get; private set; } = "ru";

    /// <summary>Событие, вызываемое после успешной смены языка.</summary>
    public static event Action? LanguageChanged;

    /// <summary>Устанавливает указанный язык интерфейса.</summary>
    /// <param name="language">Код языка: "ru" или "en".</param>
    public static void SetLanguage(string language)
    {
        if (Application.Current == null)
        {
            return;
        }

        language = language.Trim().ToLowerInvariant();

        if (language != "ru" && language != "en")
        {
            throw new ArgumentException("Поддерживаются только языки ru и en.", nameof(language));
        }

        if (CurrentLanguage == language && _currentDictionary != null)
        {
            return;
        }

        var newDictionary = new ResourceDictionary
        {
            Source = new Uri($"/TaskManager.UI;component/Resources/Languages/Strings.{language}.xaml", UriKind.Relative)
        };

        var dictionaries = Application.Current.Resources.MergedDictionaries;

        if (_currentDictionary != null)
        {
            dictionaries.Remove(_currentDictionary);
        }

        dictionaries.Add(newDictionary);

        _currentDictionary = newDictionary;
        CurrentLanguage = language;

        LanguageChanged?.Invoke();
    }
}