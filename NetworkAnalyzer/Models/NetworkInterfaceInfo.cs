using System.Collections.Generic;

namespace NetworkAnalyzer.Models;

/// <summary>
/// Сведения об одном сетевом интерфейсе компьютера.
/// </summary>
public class NetworkInterfaceInfo
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InterfaceType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string MacAddress { get; set; } = string.Empty;
    public string Speed { get; set; } = string.Empty;

    /// <summary>IP-адреса (IPv4/IPv6) и их маски подсети.</summary>
    public List<string> IpAddresses { get; set; } = new();
    public List<string> SubnetMasks { get; set; } = new();

    public string IpAddressesText => IpAddresses.Count > 0 ? string.Join(", ", IpAddresses) : "—";
    public string SubnetMasksText => SubnetMasks.Count > 0 ? string.Join(", ", SubnetMasks) : "—";

    // В списке отображаем имя интерфейса.
    public override string ToString() => Name;
}
