using CALCULADORA_REDES.Core;
using QuestPDF;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

QuestPDF.Settings.License = LicenseType.Community;  // Licencia Community de QuestPDF

static int ReadInt(string prompt, Func<int, bool>? validate = null, string? errorMsg = null)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (int.TryParse(s, out var v) && (validate == null || validate(v))) return v;
        Console.WriteLine(errorMsg ?? "Valor inválido. Intenta de nuevo.");
    }
}

Console.WriteLine("=== CALCULADORA DE REDES (FLSM / VLSM) ===");
Console.Write("Ingresa la red base en CIDR (ej. 192.168.10.0/24): ");
var cidr = Console.ReadLine()!.Trim();

Console.WriteLine();
Console.WriteLine("¿Qué deseas calcular?");
Console.WriteLine("  1) FLSM por número de subredes");
Console.WriteLine("  2) FLSM por hosts por subred");
Console.WriteLine("  3) VLSM por lista de hosts");
var opcion = ReadInt("Opción [1-3]: ", v => v is >= 1 and <= 3);

CalculatedPlan plan;

switch (opcion)
{
    case 1:
        {
            var n = ReadInt("Número de subredes requeridas: ", v => v > 0);
            plan = FlsmCalculator.BySubnets(cidr, n);
            break;
        }
    case 2:
        {
            var h = ReadInt("Hosts por subred requeridos: ", v => v > 0);
            plan = FlsmCalculator.ByHostsPerSubnet(cidr, h);
            break;
        }
    default:
        {
            Console.Write("Escribe los hosts requeridos separados por comas (ej. 60,28,12,6): ");
            var raw = Console.ReadLine() ?? "";
            var hosts = raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                           .Select(x => x.Trim())
                           .Select(x => int.TryParse(x, out var v) ? v : -1)
                           .Where(v => v > 0)
                           .ToList();
            if (hosts.Count == 0)
            {
                Console.WriteLine("No se detectaron números válidos. Saliendo...");
                return;
            }
            plan = VlsmCalculator.Build(cidr, hosts);
            break;
        }
}

var outDir = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "CALCULADORA_REDES_OUT"
);
Directory.CreateDirectory(outDir);

try
{
    // Exportar
    var xlsx = ExportXlsx.ToWorkbook(plan);
    File.WriteAllBytes(Path.Combine(outDir, "subnetting.xlsx"), xlsx);

    var pdf = ExportPdf.ToPdf(plan);
    File.WriteAllBytes(Path.Combine(outDir, "subnetting.pdf"), pdf);

    Console.WriteLine();
    Console.WriteLine("✅ Cálculo realizado.");
    Console.WriteLine("📁 Archivos generados en: " + outDir);
}
catch (Exception ex)
{
    Console.WriteLine("⚠️ Ocurrió un error al exportar:");
    Console.WriteLine(ex.ToString());
}

Console.WriteLine("Presiona cualquier tecla para salir...");
Console.ReadKey();
