using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using HttpMonitor.Models;
using HttpMonitor.Services;

namespace HttpMonitor;

public partial class MainWindow : Window
{
    private readonly HttpServerService _server = new();
    private readonly HttpClientService _client = new();

    // Полный журнал всех запросов (входящих и исходящих).
    private readonly List<RequestLog> _allLogs = new();
    // Отфильтрованный список, привязанный к таблице.
    private readonly ObservableCollection<RequestLog> _filteredLogs = new();

    private const string LogFilePath = "logs.txt";

    public MainWindow()
    {
        InitializeComponent();

        LogGrid.ItemsSource = _filteredLogs;

        // События запросов приходят из фоновых потоков — переводим в UI-поток.
        _server.RequestLogged += log => Dispatcher.Invoke(() => OnRequestLogged(log));
        _client.RequestLogged += log => Dispatcher.Invoke(() => OnRequestLogged(log));
    }

    // ---------------- Сервер ----------------

    private void StartServerButton_Click(object sender, RoutedEventArgs e)
    {
        if (_server.IsRunning)
        {
            _server.Stop();
            StartServerButton.Content = "Запустить сервер";
            ServerStatus.Text = "Сервер остановлен";
            ServerStatus.Foreground = Brushes.DarkRed;
            return;
        }

        if (!int.TryParse(PortBox.Text.Trim(), out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Укажите корректный порт (1–65535).", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _server.Start(port);
            StartServerButton.Content = "Остановить сервер";
            ServerStatus.Text = $"Сервер работает на http://localhost:{port}/";
            ServerStatus.Foreground = Brushes.Green;
            AppendServerLog($"=== Сервер запущен на порту {port} ===");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось запустить сервер:\n{ex.Message}\n\n" +
                "Возможно, порт занят или требуются права администратора.",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ---------------- Клиент ----------------

    private async void SendRequestButton_Click(object sender, RoutedEventArgs e)
    {
        string url = ClientUrlBox.Text.Trim();
        string method = (MethodBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "GET";
        string body = ClientBodyBox.Text;

        if (string.IsNullOrWhiteSpace(url))
        {
            MessageBox.Show("Введите URL.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ClientResponseBox.Text = "Отправка запроса...";
        ClientResult result = await _client.SendAsync(url, method, body);

        ClientResponseBox.Text =
            $"HTTP {result.StatusCode}  ({result.DurationMs} мс)\n" +
            new string('-', 50) + "\n" +
            result.Body;
    }

    // ---------------- Журнал и статистика ----------------

    private void OnRequestLogged(RequestLog log)
    {
        _allLogs.Add(log);

        // Входящие запросы дополнительно пишем в журнал сервера.
        if (log.Direction == LogDirection.Incoming)
            AppendServerLog(log.ToDetailed());

        AppendToFile(log);
        ApplyFilter();
        UpdateStats();
        DrawChart();
    }

    private void AppendServerLog(string text)
    {
        ServerLogBox.AppendText(text + "\n");
        ServerLogBox.ScrollToEnd();
    }

    private void AppendToFile(RequestLog log)
    {
        try
        {
            File.AppendAllText(LogFilePath, log.ToLine() + Environment.NewLine);
        }
        catch
        {
            // Не прерываем работу из-за ошибки записи в файл.
        }
    }

    private void UpdateStats()
    {
        StatsBox.Text =
            $"GET: {_server.GetCount} | POST: {_server.PostCount} | " +
            $"Всего входящих: {_server.TotalCount} | " +
            $"Сообщений сохранено: {_server.MessageCount} | " +
            $"Среднее время: {_server.AverageProcessingMs:0.##} мс";
    }

    // ---------------- Фильтрация ----------------

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        // Событие фильтра может сработать во время загрузки XAML,
        // когда часть элементов ещё не создана.
        if (!IsInitialized || FilterMethodBox is null || FilterStatusBox is null)
            return;

        string methodFilter = (FilterMethodBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";
        string statusFilter = FilterStatusBox.Text.Trim();

        IEnumerable<RequestLog> query = _allLogs;

        if (methodFilter != "Все")
            query = query.Where(l => l.Method.Equals(methodFilter, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(statusFilter) && int.TryParse(statusFilter, out int status))
            query = query.Where(l => l.StatusCode == status);

        _filteredLogs.Clear();
        foreach (RequestLog log in query)
            _filteredLogs.Add(log);
    }

    // ---------------- График нагрузки ----------------

    /// <summary>Рисует столбчатый график числа запросов по минутам.</summary>
    private void DrawChart()
    {
        ChartCanvas.Children.Clear();
        if (_allLogs.Count == 0) return;

        // Группируем запросы по минуте.
        var groups = _allLogs
            .GroupBy(l => new DateTime(l.Timestamp.Year, l.Timestamp.Month, l.Timestamp.Day,
                                       l.Timestamp.Hour, l.Timestamp.Minute, 0))
            .OrderBy(g => g.Key)
            .Select(g => new { Minute = g.Key, Count = g.Count() })
            .TakeLast(20)
            .ToList();

        if (groups.Count == 0) return;

        double width = ChartCanvas.ActualWidth > 0 ? ChartCanvas.ActualWidth : 600;
        double height = ChartCanvas.ActualHeight > 0 ? ChartCanvas.ActualHeight : 120;
        int max = groups.Max(g => g.Count);
        double barWidth = width / groups.Count;

        for (int i = 0; i < groups.Count; i++)
        {
            double barHeight = max == 0 ? 0 : (groups[i].Count / (double)max) * (height - 20);

            var rect = new Rectangle
            {
                Width = Math.Max(4, barWidth - 4),
                Height = barHeight,
                Fill = new SolidColorBrush(Color.FromRgb(0x2A, 0x7A, 0xDE))
            };
            Canvas.SetLeft(rect, i * barWidth + 2);
            Canvas.SetTop(rect, height - barHeight - 16);
            ChartCanvas.Children.Add(rect);

            var countLabel = new TextBlock { Text = groups[i].Count.ToString(), FontSize = 10 };
            Canvas.SetLeft(countLabel, i * barWidth + 2);
            Canvas.SetTop(countLabel, height - barHeight - 30);
            ChartCanvas.Children.Add(countLabel);

            var timeLabel = new TextBlock { Text = groups[i].Minute.ToString("HH:mm"), FontSize = 9 };
            Canvas.SetLeft(timeLabel, i * barWidth + 2);
            Canvas.SetTop(timeLabel, height - 14);
            ChartCanvas.Children.Add(timeLabel);
        }
    }

    // ---------------- Сохранение логов ----------------

    private void SaveLogsButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            File.WriteAllLines(LogFilePath, _allLogs.Select(l => l.ToLine()));
            string fullPath = System.IO.Path.GetFullPath(LogFilePath);
            MessageBox.Show($"Логи сохранены в файл:\n{fullPath}", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось сохранить логи:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _server.Stop();
        base.OnClosed(e);
    }
}
