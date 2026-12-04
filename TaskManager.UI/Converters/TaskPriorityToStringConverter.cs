using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using TaskManager.Domain.Enums;

namespace TaskManager.UI.Converters;

/// <summary>
/// Конвертер приоритета задачи в локализованную строку
/// (ключи PriorityLow / PriorityMedium / PriorityHigh / PriorityCritical).
/// </summary>
public class TaskPriorityToStringConverter : IValueConverter
{
    /// <summary>Преобразует значение <see cref="TaskPriority"/> в локализованную строку.</summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not TaskPriority priority)
        {
            return string.Empty;
        }

        string key = priority switch
        {
            TaskPriority.Low => "PriorityLow",
            TaskPriority.Medium => "PriorityMedium",
            TaskPriority.High => "PriorityHigh",
            TaskPriority.Critical => "PriorityCritical",
            _ => priority.ToString()
        };

        return Application.Current.TryFindResource(key)?.ToString() ?? key;
    }

    /// <summary>Обратное преобразование не поддерживается.</summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}