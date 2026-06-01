using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using NetworkAnalyzer.Models;

namespace NetworkAnalyzer.Services;

/// <summary>
/// Работа с сетевыми интерфейсами, ping, DNS и определением типа адреса.
/// Использует System.Net.NetworkInformation.
/// </summary>
public class NetworkService
{
    /// <summary>Возвращает список всех сетевых интерфейсов компьютера.</summary>
    public List<NetworkInterfaceInfo> GetInterfaces()
    {
        var result = new List<NetworkInterfaceInfo>();

        foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            var info = new NetworkInterfaceInfo
            {
                Name = ni.Name,
                Description = ni.Description,
                InterfaceType = ni.NetworkInterfaceType.ToString(),
                Status = ni.OperationalStatus.ToString(),
                MacAddress = FormatMac(ni.GetPhysicalAddress()),
                Speed = FormatSpeed(ni.Speed)
            };

            IPInterfaceProperties props = ni.GetIPProperties();
            foreach (UnicastIPAddressInformation addr in props.UnicastAddresses)
            {
                info.IpAddresses.Add(addr.Address.ToString());

                // Маска подсети есть только у IPv4.
                if (addr.Address.AddressFamily == AddressFamily.InterNetwork
                    && addr.IPv4Mask is { } mask
                    && !Equals(mask, IPAddress.Any))
                {
                    info.SubnetMasks.Add(mask.ToString());
                }
            }

            result.Add(info);
        }

        return result;
    }

    /// <summary>Проверяет доступность хоста с помощью ping.</summary>
    public async Task<string> PingAsync(string host, int timeoutMs = 3000)
    {
        if (string.IsNullOrWhiteSpace(host))
            return "Не указан хост для ping.";

        try
        {
            using var ping = new Ping();
            PingReply reply = await ping.SendPingAsync(host, timeoutMs);

            if (reply.Status == IPStatus.Success)
            {
                return $"Хост '{host}' доступен.\n" +
                       $"  Адрес: {reply.Address}\n" +
                       $"  Время отклика: {reply.RoundtripTime} мс\n" +
                       $"  TTL: {reply.Options?.Ttl.ToString() ?? "—"}";
            }

            return $"Хост '{host}' недоступен. Статус: {reply.Status}";
        }
        catch (Exception ex)
        {
            return $"Ошибка ping для '{host}': {ex.Message}";
        }
    }

    /// <summary>Получает DNS-информацию по хосту: IP-адреса и каноническое имя.</summary>
    public async Task<string> GetDnsInfoAsync(string host)
    {
        if (string.IsNullOrWhiteSpace(host))
            return "Не указан хост для DNS-запроса.";

        try
        {
            IPHostEntry entry = await Dns.GetHostEntryAsync(host);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"DNS-информация для '{host}':");
            sb.AppendLine($"  Каноническое имя: {entry.HostName}");

            if (entry.Aliases.Length > 0)
                sb.AppendLine($"  Псевдонимы: {string.Join(", ", entry.Aliases)}");

            sb.AppendLine("  IP-адреса:");
            foreach (IPAddress ip in entry.AddressList)
                sb.AppendLine($"    {ip}  ({GetAddressType(ip)})");

            return sb.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            return $"Не удалось получить DNS-информацию для '{host}': {ex.Message}";
        }
    }

    /// <summary>Определяет тип адреса: loopback, локальный (частный) или публичный.</summary>
    public string GetAddressType(IPAddress ip)
    {
        if (IPAddress.IsLoopback(ip))
            return "loopback";

        if (ip.AddressFamily == AddressFamily.InterNetwork)
        {
            byte[] b = ip.GetAddressBytes();

            // Частные диапазоны IPv4 (RFC 1918):
            // 10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16
            bool isPrivate =
                b[0] == 10 ||
                (b[0] == 172 && b[1] >= 16 && b[1] <= 31) ||
                (b[0] == 192 && b[1] == 168);

            // Link-local 169.254.0.0/16
            bool isLinkLocal = b[0] == 169 && b[1] == 254;

            if (isPrivate) return "локальный (частный)";
            if (isLinkLocal) return "link-local (автонастройка)";
            return "публичный";
        }

        if (ip.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (ip.IsIPv6LinkLocal) return "link-local (IPv6)";
            if (ip.IsIPv6SiteLocal) return "site-local (IPv6)";
            return "публичный (IPv6)";
        }

        return "неизвестный";
    }

    /// <summary>Определяет тип адреса по строке (хост или IP).</summary>
    public string GetAddressTypeByHost(string host)
    {
        if (string.IsNullOrWhiteSpace(host))
            return "—";

        if (IPAddress.TryParse(host, out IPAddress? ip))
            return GetAddressType(ip);

        // Для доменного имени попробуем разрешить.
        try
        {
            IPAddress[] addrs = Dns.GetHostAddresses(host);
            if (addrs.Length > 0)
                return GetAddressType(addrs[0]);
        }
        catch
        {
            // ignore — не удалось разрешить
        }

        return "не удалось определить";
    }

    private static string FormatMac(PhysicalAddress mac)
    {
        byte[] bytes = mac.GetAddressBytes();
        if (bytes.Length == 0)
            return "—";
        return string.Join(":", Array.ConvertAll(bytes, b => b.ToString("X2")));
    }

    private static string FormatSpeed(long speed)
    {
        if (speed < 0)
            return "неизвестно";

        double bits = speed;
        string[] units = { "бит/с", "Кбит/с", "Мбит/с", "Гбит/с", "Тбит/с" };
        int unit = 0;
        while (bits >= 1000 && unit < units.Length - 1)
        {
            bits /= 1000;
            unit++;
        }
        return $"{bits:0.##} {units[unit]}";
    }
}
