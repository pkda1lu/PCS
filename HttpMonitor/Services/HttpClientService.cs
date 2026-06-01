using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using HttpMonitor.Models;

namespace HttpMonitor.Services;

/// <summary>Результат выполнения исходящего HTTP-запроса.</summary>
public class ClientResult
{
    public int StatusCode { get; set; }
    public string Body { get; set; } = string.Empty;
    public long DurationMs { get; set; }
}

/// <summary>HTTP-клиент на базе HttpClient для отправки GET/POST запросов.</summary>
public class HttpClientService
{
    private static readonly HttpClient Client = new();

    /// <summary>Вызывается после выполнения запроса (для журнала).</summary>
    public event Action<RequestLog>? RequestLogged;

    /// <summary>Отправляет GET или POST запрос на указанный URL.</summary>
    public async Task<ClientResult> SendAsync(string url, string method, string jsonBody)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var result = new ClientResult();

        try
        {
            using var requestMessage = new HttpRequestMessage(
                method.ToUpperInvariant() == "POST" ? HttpMethod.Post : HttpMethod.Get,
                url);

            if (requestMessage.Method == HttpMethod.Post && !string.IsNullOrWhiteSpace(jsonBody))
                requestMessage.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await Client.SendAsync(requestMessage);
            result.StatusCode = (int)response.StatusCode;
            result.Body = await response.Content.ReadAsStringAsync();
        }
        catch (Exception ex)
        {
            result.StatusCode = 0;
            result.Body = $"Ошибка запроса: {ex.Message}";
        }

        sw.Stop();
        result.DurationMs = sw.ElapsedMilliseconds;

        RequestLogged?.Invoke(new RequestLog
        {
            Direction = LogDirection.Outgoing,
            Method = method.ToUpperInvariant(),
            Url = url,
            Body = jsonBody,
            StatusCode = result.StatusCode,
            DurationMs = result.DurationMs
        });

        return result;
    }
}
