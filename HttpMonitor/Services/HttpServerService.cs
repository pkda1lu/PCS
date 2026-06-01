using System;
using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HttpMonitor.Models;

namespace HttpMonitor.Services;

/// <summary>
/// HTTP-сервер на базе HttpListener.
/// Поддерживает GET (состояние сервера) и POST (приём JSON-сообщений),
/// ведёт статистику и многопоточно обрабатывает запросы.
/// </summary>
public class HttpServerService
{
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly DateTime _startedAt = DateTime.Now;

    // Принятые по POST сообщения.
    private readonly ConcurrentBag<StoredMessage> _messages = new();

    // Счётчики статистики (потокобезопасные).
    private int _getCount;
    private int _postCount;
    private long _totalProcessingMs;
    private int _processedCount;

    public bool IsRunning => _listener?.IsListening == true;

    public int GetCount => _getCount;
    public int PostCount => _postCount;
    public int TotalCount => _processedCount;
    public int MessageCount => _messages.Count;

    public double AverageProcessingMs =>
        _processedCount == 0 ? 0 : (double)_totalProcessingMs / _processedCount;

    /// <summary>Вызывается при поступлении запроса (для журнала и графика).</summary>
    public event Action<RequestLog>? RequestLogged;

    /// <summary>Запускает сервер на указанном порту.</summary>
    public void Start(int port)
    {
        if (IsRunning)
            return;

        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{port}/");
        _listener.Start();

        _cts = new CancellationTokenSource();
        // Цикл приёма запросов в фоновом потоке.
        _ = Task.Run(() => AcceptLoopAsync(_cts.Token));
    }

    /// <summary>Останавливает сервер.</summary>
    public void Stop()
    {
        _cts?.Cancel();
        _listener?.Stop();
        _listener?.Close();
        _listener = null;
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested && _listener is { IsListening: true })
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch
            {
                // Слушатель остановлен — выходим из цикла.
                break;
            }

            // Каждый запрос обрабатывается параллельно (многопоточность).
            _ = Task.Run(() => HandleRequestAsync(context));
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        HttpListenerRequest request = context.Request;
        HttpListenerResponse response = context.Response;

        string method = request.HttpMethod;
        string body = await ReadBodyAsync(request);
        string headers = FormatHeaders(request);

        string responseText;
        int statusCode = 200;

        try
        {
            if (method == "GET")
            {
                Interlocked.Increment(ref _getCount);
                responseText = BuildStatusJson();
            }
            else if (method == "POST")
            {
                Interlocked.Increment(ref _postCount);
                responseText = HandlePost(body, out statusCode);
            }
            else
            {
                statusCode = 405;
                responseText = JsonSerializer.Serialize(new { error = "Метод не поддерживается" });
            }
        }
        catch (Exception ex)
        {
            statusCode = 500;
            responseText = JsonSerializer.Serialize(new { error = ex.Message });
        }

        byte[] buffer = Encoding.UTF8.GetBytes(responseText);
        response.StatusCode = statusCode;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer);
        response.OutputStream.Close();

        sw.Stop();
        Interlocked.Add(ref _totalProcessingMs, sw.ElapsedMilliseconds);
        Interlocked.Increment(ref _processedCount);

        RequestLogged?.Invoke(new RequestLog
        {
            Direction = LogDirection.Incoming,
            Method = method,
            Url = request.Url?.ToString() ?? string.Empty,
            Headers = headers,
            Body = body,
            StatusCode = statusCode,
            DurationMs = sw.ElapsedMilliseconds
        });
    }

    /// <summary>Обрабатывает POST: принимает {"message":"..."} и возвращает id.</summary>
    private string HandlePost(string body, out int statusCode)
    {
        statusCode = 200;
        try
        {
            using JsonDocument doc = JsonDocument.Parse(body);
            string? message = doc.RootElement.TryGetProperty("message", out JsonElement m)
                ? m.GetString()
                : null;

            if (string.IsNullOrEmpty(message))
            {
                statusCode = 400;
                return JsonSerializer.Serialize(new { error = "Поле 'message' обязательно" });
            }

            var stored = new StoredMessage { Message = message };
            _messages.Add(stored);

            return JsonSerializer.Serialize(new
            {
                id = stored.Id,
                status = "сохранено",
                receivedAt = stored.ReceivedAt
            });
        }
        catch (JsonException)
        {
            statusCode = 400;
            return JsonSerializer.Serialize(new { error = "Некорректный JSON" });
        }
    }

    /// <summary>Формирует JSON о текущем состоянии сервера.</summary>
    private string BuildStatusJson()
    {
        TimeSpan uptime = DateTime.Now - _startedAt;
        return JsonSerializer.Serialize(new
        {
            status = "работает",
            uptime = uptime.ToString(@"hh\:mm\:ss"),
            totalRequests = _processedCount,
            getRequests = _getCount,
            postRequests = _postCount,
            storedMessages = _messages.Count,
            averageProcessingMs = Math.Round(AverageProcessingMs, 2)
        });
    }

    private static async Task<string> ReadBodyAsync(HttpListenerRequest request)
    {
        if (!request.HasEntityBody)
            return string.Empty;

        using var reader = new System.IO.StreamReader(request.InputStream, request.ContentEncoding);
        return await reader.ReadToEndAsync();
    }

    private static string FormatHeaders(HttpListenerRequest request)
    {
        var sb = new StringBuilder();
        foreach (string? key in request.Headers.AllKeys)
            sb.Append($"{key}={request.Headers[key]}; ");
        return sb.ToString().TrimEnd();
    }
}
