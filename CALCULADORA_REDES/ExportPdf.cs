using System.IO;
using CALCULADORA_REDES.Core;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

public static class ExportPdf
{
    public static byte[] ToPdf(params CalculatedPlan[] planes)
    {
        return Document.Create(container =>
        {
            foreach (var plan in planes)
            {
                container.Page(page =>
                {
                    page.Margin(36);
                    page.Header().Text($"Calculadora {plan.Tipo}").FontSize(18).SemiBold();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Red base: {plan.IpBase}/{plan.PrefixBase}");
                        col.Item().Text("Resultados:");

                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(1); // NO SUBRED
                                c.RelativeColumn(2); // HOST SOLICITADOS
                                c.RelativeColumn(2); // HOST ENCONTRADOS
                                c.RelativeColumn(3); // DIRECCION DE RED
                                c.RelativeColumn(1); // PREFIJO
                                c.RelativeColumn(3); // IP INICIAL
                                c.RelativeColumn(3); // IP FINAL
                                c.RelativeColumn(3); // BROADCAST
                                c.RelativeColumn(3); // MASCARA
                            });

                            t.Header(h =>
                            {
                                h.Cell().Text("NO SUBRED");
                                h.Cell().Text("HOST SOLICITADOS");
                                h.Cell().Text("HOST ENCONTRADOS");
                                h.Cell().Text("DIRECCION DE RED");
                                h.Cell().Text("PREFIJO");
                                h.Cell().Text("IP INICIAL");
                                h.Cell().Text("IP FINAL");
                                h.Cell().Text("BROADCAST");
                                h.Cell().Text("MASCARA DE SUBRED");
                            });

                            int subNum = 1;
                            foreach (var s in plan.Subredes)
                            {
                                t.Cell().Text(subNum++.ToString());
                                t.Cell().Text(s.HostsRequeridos.ToString());
                                t.Cell().Text(s.HostsDisponibles.ToString());
                                t.Cell().Text(s.Network);
                                t.Cell().Text(s.Prefix.ToString());
                                t.Cell().Text(s.FirstHost);
                                t.Cell().Text(s.LastHost);
                                t.Cell().Text(s.Broadcast);
                                t.Cell().Text(s.Mask);
                            }
                        });

                        col.Item().Text("Pasos del cálculo:");
                        foreach (var p in plan.Pasos)
                            col.Item().Text($"• {p.Explicacion}");
                    });

                    page.Footer().AlignRight().Text(text =>
                    {
                        text.Span("Página ");
                        text.CurrentPageNumber();
                        text.Span(" de ");
                        text.TotalPages();
                    });
                });
            }
        }).GeneratePdf();
    }
}
