using System;

namespace HttpMonitor.Models;

/// <summary>Сообщение, принятое сервером по POST-запросу.</summary>
public class StoredMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Message { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; } = DateTime.Now;
}
