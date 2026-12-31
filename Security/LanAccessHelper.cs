using System.Net;
using System.Net.Sockets;

namespace API_AIDI.Security;

/// <summary>
/// Kiểm tra địa chỉ IP client có thuộc mạng LAN nội bộ (RFC1918 / loopback) hay không.
/// </summary>
public static class LanAccessHelper
{
    public static bool IsLanAddress(IPAddress? remoteIp)
    {
        if (remoteIp == null) return false;

        // Chuẩn hóa địa chỉ IPv4-mapped IPv6 (ví dụ ::ffff:192.168.0.10 -> 192.168.0.10)
        if (remoteIp.IsIPv4MappedToIPv6)
        {
            remoteIp = remoteIp.MapToIPv4();
        }

        if (IPAddress.IsLoopback(remoteIp)) return true;

        if (remoteIp.AddressFamily == AddressFamily.InterNetwork)
        {
            var bytes = remoteIp.GetAddressBytes();
            // 10.0.0.0/8
            if (bytes[0] == 10) return true;
            // 172.16.0.0/12
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
            // 192.168.0.0/16
            if (bytes[0] == 192 && bytes[1] == 168) return true;
            // 169.254.0.0/16 (link-local)
            if (bytes[0] == 169 && bytes[1] == 254) return true;
            return false;
        }

        if (remoteIp.AddressFamily == AddressFamily.InterNetworkV6)
        {
            // Unique Local Address (fc00::/7) hoặc Link-Local (fe80::/10)
            var bytes = remoteIp.GetAddressBytes();
            if ((bytes[0] & 0xFE) == 0xFC) return true;
            if (remoteIp.IsIPv6LinkLocal) return true;
        }

        return false;
    }

    public static string FormatIp(IPAddress? remoteIp)
    {
        if (remoteIp == null) return "unknown";
        return remoteIp.IsIPv4MappedToIPv6 ? remoteIp.MapToIPv4().ToString() : remoteIp.ToString();
    }

    public static string? MaskApiKey(string? rawKey)
    {
        if (string.IsNullOrWhiteSpace(rawKey)) return null;
        var trimmed = rawKey.Trim();
        if (trimmed.Length <= 8) return "****";
        return $"{trimmed[..4]}****{trimmed[^4..]}";
    }
}
