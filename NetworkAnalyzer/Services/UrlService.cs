using System;

namespace NetworkAnalyzer.Services;

/// <summary>
/// Парсинг и проверка корректности URL/URI с помощью класса Uri.
/// </summary>
public class UrlService
{
    /// <summary>Проверяет, является ли строка корректным абсолютным URL.</summary>
    public bool IsValid(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }

    /// <summary>
    /// Разбирает URL на компоненты. Возвращает false, если URL некорректен.
    /// </summary>
    public bool TryParse(string url, out Uri? uri)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out uri);
    }

    /// <summary>Формирует текстовое описание компонентов URL.</summary>
    public string Describe(Uri uri)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Исходный URL: {uri.AbsoluteUri}");
        sb.AppendLine($"  Схема (протокол): {uri.Scheme}");
        sb.AppendLine($"  Хост: {uri.Host}");
        sb.AppendLine($"  Порт: {(uri.IsDefaultPort ? $"{uri.Port} (по умолчанию)" : uri.Port.ToString())}");
        sb.AppendLine($"  Путь: {(string.IsNullOrEmpty(uri.AbsolutePath) ? "—" : uri.AbsolutePath)}");
        sb.AppendLine($"  Параметры запроса: {(string.IsNullOrEmpty(uri.Query) ? "—" : uri.Query)}");
        sb.AppendLine($"  Фрагмент: {(string.IsNullOrEmpty(uri.Fragment) ? "—" : uri.Fragment)}");

        if (!string.IsNullOrEmpty(uri.UserInfo))
            sb.AppendLine($"  Данные пользователя: {uri.UserInfo}");

        return sb.ToString().TrimEnd();
    }
}
