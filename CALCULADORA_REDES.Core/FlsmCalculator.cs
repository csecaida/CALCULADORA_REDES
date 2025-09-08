namespace CALCULADORA_REDES.Core;

public static class FlsmCalculator
{
    public static CalculatedPlan BySubnets(string cidr, int numSubnets)
    {
        var (ipBaseStr, pBase) = ParseCidr(cidr);
        var pasos = new List<SubnetStep>
        {
            new("FLSM", $"Entrada: {cidr}, subredes requeridas = {numSubnets}")
        };

        int b = IpMath.SmallestBForSubnets(numSubnets);
        int pNuevo = pBase + b;
        uint block = 1u << (32 - pNuevo);

        pasos.Add(new("FLSM", $"Se requieren {b} bits de subred porque 2^{b} ≥ {numSubnets}. Prefijo nuevo = /{pNuevo}."));
        pasos.Add(new("FLSM", $"Tamaño de bloque = 2^(32-{pNuevo}) = {block} direcciones."));

        return BuildFlsmPlan(ipBaseStr, pBase, pNuevo, pasos, hostsReq: -1);
    }

    public static CalculatedPlan ByHostsPerSubnet(string cidr, int hostsPerSubnet)
    {
        var (ipBaseStr, pBase) = ParseCidr(cidr);
        var pasos = new List<SubnetStep>
        {
            new("FLSM", $"Entrada: {cidr}, hosts por subred requeridos = {hostsPerSubnet}")
        };

        int h = IpMath.SmallestHForHosts(hostsPerSubnet);
        int pNuevo = 32 - h;
        uint block = 1u << (32 - pNuevo);

        pasos.Add(new("FLSM", $"Se requieren {h} bits de host porque 2^{h}-2 ≥ {hostsPerSubnet}. Prefijo nuevo = /{pNuevo}."));
        pasos.Add(new("FLSM", $"Tamaño de bloque = {block} direcciones."));

        return BuildFlsmPlan(ipBaseStr, pBase, pNuevo, pasos, hostsPerSubnet);
    }

    private static CalculatedPlan BuildFlsmPlan(string ipBaseStr, int pBase, int pNuevo,
        List<SubnetStep> pasos, int hostsReq)
    {
        uint ipBase = IpMath.ToUInt(ipBaseStr);
        uint mask = IpMath.MaskFromPrefix(pBase);
        uint networkBase = ipBase & mask;

        uint block = 1u << (32 - pNuevo);
        var subredes = new List<SubnetResult>();
        int hostsDisp = (int)((1u << (32 - pNuevo)) - 2u);

        // cuántas subredes caben dentro de la red base
        uint totalDirBase = 1u << (32 - pBase);
        int nSubs = (int)(totalDirBase / block);

        for (int k = 0; k < nSubs; k++)
        {
            uint net = networkBase + (uint)k * block;
            uint bc = net + block - 1;
            var first = net + 1;
            var last = bc - 1;

            subredes.Add(new(
                Network: IpMath.ToIp(net),
                Broadcast: IpMath.ToIp(bc),
                Mask: IpMath.ToIp(IpMath.MaskFromPrefix(pNuevo)),
                Prefix: pNuevo,
                FirstHost: IpMath.ToIp(first),
                LastHost: IpMath.ToIp(last),
                HostsDisponibles: hostsDisp,
                HostsRequeridos: hostsReq > 0 ? hostsReq : 0,
                Sobra: hostsReq > 0 ? hostsDisp - hostsReq : hostsDisp
            ));
        }

        pasos.Add(new("FLSM", $"Generadas {subredes.Count} subred(es) de /{pNuevo} dentro de la red base /{pBase}."));
        return new CalculatedPlan("FLSM", ipBaseStr, pBase, pasos, subredes);
    }

    private static (string ip, int prefix) ParseCidr(string cidr)
    {
        var parts = cidr.Split('/');
        return (parts[0], int.Parse(parts[1]));
    }
}
