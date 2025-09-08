using System.Net;

namespace CALCULADORA_REDES.Core;

public static class IpMath
{
    public static uint ToUInt(string ip)
    {
        var bytes = IPAddress.Parse(ip).GetAddressBytes();
        if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
        return BitConverter.ToUInt32(bytes, 0);
    }

    public static string ToIp(uint val)
    {
        var bytes = BitConverter.GetBytes(val);
        if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
        return new IPAddress(bytes).ToString();
    }

    public static uint MaskFromPrefix(int prefix)
        => prefix == 0 ? 0u : ~((1u << (32 - prefix)) - 1u);

    public static int SmallestHForHosts(int hosts) // mínimo h: 2^h - 2 >= hosts
    {
        for (int h = 2; h <= 30; h++)
            if (((1u << h) - 2u) >= hosts) return h;
        throw new ArgumentException("Hosts fuera de rango.");
    }

    public static int SmallestBForSubnets(int n) // mínimo b: 2^b >= n
    {
        for (int b = 0; b <= 16; b++)
            if ((1u << b) >= n) return b;
        throw new ArgumentException("Subredes fuera de rango.");
    }

    public static uint Align(uint value, uint blockSize) // alinear al múltiplo del bloque
        => (value % blockSize == 0) ? value : (value / blockSize + 1) * blockSize;
}
