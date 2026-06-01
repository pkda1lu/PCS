using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using NetworkAnalyzer.Models;
using NetworkAnalyzer.Services;

namespace NetworkAnalyzer;

public partial class MainWindow : Window
{
    private readonly NetworkService _network = new();
    private readonly UrlService _urlService = new();
    private readonly ObservableCollection<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();
        HistoryList.ItemsSource = _history;
        LoadInterfaces();
    }

    private void LoadInterfaces()
    {
        try
        {
            InterfacesList.ItemsSource = _network.GetInterfaces();
            if (InterfacesList.Items.Count > 0)
                InterfacesList.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось получить список интерфейсов:\n{ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e) => LoadInterfaces();

    private void InterfacesList_SelectionChanged(object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (InterfacesList.SelectedItem is not NetworkInterfaceInfo info)
        {
            InterfaceInfoBox.Text = string.Empty;
            return;
        }

        InterfaceInfoBox.Text =
            $"Имя: {info.Name}\n" +
            $"Описание: {info.Description}\n" +
            $"Тип интерфейса: {info.InterfaceType}\n" +
            $"Состояние: {info.Status}\n" +
            $"MAC-адрес: {info.MacAddress}\n" +
            $"Скорость: {info.Speed}\n" +
            $"IP-адрес(а): {info.IpAddressesText}\n" +
            $"Маска(и) подсети: {info.SubnetMasksText}";
    }

    // ---- URL ----

    private void UrlBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            AnalyzeUrl();
    }

    private void AnalyzeUrlButton_Click(object sender, RoutedEventArgs e) => AnalyzeUrl();

    private void AnalyzeUrl()
    {
        string url = UrlBox.Text.Trim();

        if (!_urlService.TryParse(url, out Uri? uri) || uri is null)
        {
            Append($"URL '{url}' некорректен или не является абсолютным.");
            return;
        }

        Append(_urlService.Describe(uri));
        AddToHistory(uri.AbsoluteUri);
    }

    private async void PingButton_Click(object sender, RoutedEventArgs e)
    {
        string host = GetHostFromInput();
        Append($"Выполняется ping '{host}'...");
        string result = await _network.PingAsync(host);
        Append(result);
    }

    private async void DnsButton_Click(object sender, RoutedEventArgs e)
    {
        string host = GetHostFromInput();
        Append($"Запрос DNS для '{host}'...");
        string result = await _network.GetDnsInfoAsync(host);
        Append(result);
    }

    private void AddressTypeButton_Click(object sender, RoutedEventArgs e)
    {
        string host = GetHostFromInput();
        string type = _network.GetAddressTypeByHost(host);
        Append($"Тип адреса для '{host}': {type}");
    }

    /// <summary>
    /// Извлекает хост из поля URL. Если введён валидный URL — берёт его Host,
    /// иначе использует введённый текст как есть (имя хоста или IP).
    /// </summary>
    private string GetHostFromInput()
    {
        string input = UrlBox.Text.Trim();
        if (_urlService.TryParse(input, out Uri? uri) && uri is not null)
            return uri.Host;
        return input;
    }

    private void AddToHistory(string url)
    {
        if (_history.Contains(url))
            _history.Remove(url);
        _history.Insert(0, url);
    }

    private void HistoryList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (HistoryList.SelectedItem is string url)
        {
            UrlBox.Text = url;
            AnalyzeUrl();
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e) =>
        ResultsBox.Clear();

    private void Append(string text)
    {
        if (ResultsBox.Text.Length > 0)
            ResultsBox.AppendText("\n" + new string('-', 60) + "\n");
        ResultsBox.AppendText(text);
        ResultsBox.ScrollToEnd();
    }
}
