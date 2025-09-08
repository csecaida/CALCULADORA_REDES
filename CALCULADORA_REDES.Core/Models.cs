namespace CALCULADORA_REDES.Core;

public record SubnetStep(string Metodo, string Explicacion, string? DetalleBinario = null);

public record SubnetResult(
    string Network, string Broadcast, string Mask, int Prefix,
    string FirstHost, string LastHost,
    int HostsDisponibles, int HostsRequeridos, int Sobra);

public record CalculatedPlan(
    string Tipo, string IpBase, int PrefixBase,
    List<SubnetStep> Pasos, List<SubnetResult> Subredes);
