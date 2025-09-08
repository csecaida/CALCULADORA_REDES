using System.IO;
using ClosedXML.Excel;
using CALCULADORA_REDES.Core;

public static class ExportXlsx
{
    // Acepta uno o varios planes (FLSM y/o VLSM). En nuestro flujo pasamos uno.
    public static byte[] ToWorkbook(params CalculatedPlan[] planes)
    {
        using var wb = new XLWorkbook();

        foreach (var plan in planes)
        {
            var ws = wb.AddWorksheet(plan.Tipo); // "FLSM" o "VLSM"
            int r = 1;

            // Título / Datos iniciales
            ws.Cell(r++, 1).Value = "Inicial";
            r++;
            ws.Cell(r++, 1).Value = $"Red base: {plan.IpBase}/{plan.PrefixBase}";
            r++;

            // Encabezados según tu formato
            ws.Cell(r, 1).Value = "NO SUBRED";
            ws.Cell(r, 2).Value = "HOST SOLICITADOS";
            ws.Cell(r, 3).Value = "HOST ENCONTRADOS";
            ws.Cell(r, 4).Value = "DIRECCION DE RED";
            ws.Cell(r, 5).Value = "PREFIJO";
            ws.Cell(r, 6).Value = "IP INICIAL";
            ws.Cell(r, 7).Value = "IP FINAL";
            ws.Cell(r, 8).Value = "BROADCAST";
            ws.Cell(r, 9).Value = "MASCARA DE SUBRED";
            r++;

            int subNum = 1;
            foreach (var s in plan.Subredes)
            {
                ws.Cell(r, 1).Value = subNum++;
                ws.Cell(r, 2).Value = s.HostsRequeridos;    // puede ser 0 en FLSM por subredes
                ws.Cell(r, 3).Value = s.HostsDisponibles;
                ws.Cell(r, 4).Value = s.Network;
                ws.Cell(r, 5).Value = s.Prefix;
                ws.Cell(r, 6).Value = s.FirstHost;
                ws.Cell(r, 7).Value = s.LastHost;
                ws.Cell(r, 8).Value = s.Broadcast;
                ws.Cell(r, 9).Value = s.Mask;
                r++;
            }

            // Sección "Pasos" (opcional, útil para entregar el proceso)
            r++;
            ws.Cell(r++, 1).Value = "Pasos del cálculo:";
            foreach (var p in plan.Pasos)
                ws.Cell(r++, 1).Value = $"- {p.Explicacion}";

            ws.Columns().AdjustToContents();
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
