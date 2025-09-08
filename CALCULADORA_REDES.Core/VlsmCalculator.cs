using System.Linq;

namespace CALCULADORA_REDES.Core;

public static class VlsmCalculator
{
    public static CalculatedPlan Build(string cidr, IEnumerable<int> hostsList)
    {
        var (ipBaseStr, pBase) = ParseCidr(cidr);
        var pasos = new List<SubnetStep>
        {
            new("VLSM", $"Entrada: {cidr}, requerimientos: {string.Join(", ", hostsList)}")
        };

        var ordenados = hostsList.OrderByDescending(h => h).ToList();
        pasos.Add(new("VLSM", $"Se ordenan desc: {string.Join(", ", ordenados)}"));

        uint baseNet = IpMath.ToUInt(ipBaseStr) & IpMath.MaskFromPrefix(pBase);
        uint maxEnd = baseNet + (1u << (32 - pBase)) - 1u;

        var subredes = new List<SubnetResult>();
        uint cursor = baseNet;

        foreach (var req in ordenados)
        {
            int h = IpMath.SmallestHForHosts(req);
            int p = 32 - h;
            uint block = 1u << (32 - p);

            uint net = IpMath.Align(cursor, block);
            uint bc = net + block - 1;
            if (bc > maxEnd) throw new InvalidOperationException("La red base no alcanza para todos los requerimientos.");

            pasos.Add(new("VLSM", $"Req {req}: 2^{h}-2 ≥ {req} → /{p} (bloque {block}). Alineo {IpMath.ToIp(cursor)} a {IpMath.ToIp(net)}."));

            subredes.Add(new(
                Network: IpMath.ToIp(net),
                Broadcast: IpMath.ToIp(bc),
                Mask: IpMath.ToIp(IpMath.MaskFromPrefix(p)),
                Prefix: p,
                FirstHost: IpMath.ToIp(net + 1),
                LastHost: IpMath.ToIp(bc - 1),
                HostsDisponibles: (int)((1u << (32 - p)) - 2u),
                HostsRequeridos: req,
                Sobra: (int)((1u << (32 - p)) - 2u) - req
            ));
            cursor = bc + 1;
        }

        pasos.Add(new("VLSM", "Asignación completada sin superposiciones."));
        return new CalculatedPlan("VLSM", ipBaseStr, pBase, pasos, subredes);
    }

    private static (string ip, int prefix) ParseCidr(string cidr)
    {
        var parts = cidr.Split('/');
        return (parts[0], int.Parse(parts[1]));
    }
}
