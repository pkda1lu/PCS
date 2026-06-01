using System;

namespace HttpMonitor.Models;

/// <summary>Направление запроса относительно приложения.</summary>
public enum LogDirection
{
    /// <summary>Входящий запрос (получен нашим HTTP-сервером).</summary>
    Incoming,
    /// <summary>Исходящий запрос (отправлен нашим HTTP-клиентом).</summary>
    Outgoing
}

/// <summary>Одна запись журнала запроса/ответа.</summary>
public class RequestLog
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public LogDirection Direction { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Headers { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public long DurationMs { get; set; }

    public string DirectionText => Direction == LogDirection.Incoming ? "Входящий" : "Исходящий";
    public string Time => Timestamp.ToString("HH:mm:ss");

    /// <summary>Однострочное представление для текстового журнала и файла.</summary>
    public string ToLine() =>
        $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] {DirectionText,-9} {Method,-5} " +
        $"{Url}  -> {StatusCode} ({DurationMs} мс)";

    /// <summary>Развёрнутое представление с заголовками и телом.</summary>
    public string ToDetailed()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(ToLine());
        if (!string.IsNullOrWhiteSpace(Headers))
            sb.AppendLine($"    Заголовки: {Headers}");
        if (!string.IsNullOrWhiteSpace(Body))
            sb.AppendLine($"    Тело: {Body}");
        return sb.ToString().TrimEnd();
    }
}
