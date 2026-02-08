using HydroQuote.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HydroQuote.Services;

public class PdfService
{
    public byte[] GenerateEstimatePdf(Estimate e)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var materials = e.Lines.Where(x => x.Type == PriceItemType.Material).ToList();
        var services = e.Lines.Where(x => x.Type == PriceItemType.Service).ToList();

        var netTotal = materials.Sum(x => x.NetTotal) + services.Sum(x => x.NetTotal);
        var grossTotal = materials.Sum(x => x.GrossTotal) + services.Sum(x => x.GrossTotal);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);

                page.Header().Text($"Wycena: {e.Number}").FontSize(18).SemiBold();

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Wykonawca").SemiBold();
                            c.Item().Text(e.CompanyNameSnapshot);
                            if (!string.IsNullOrWhiteSpace(e.CompanyAddressSnapshot)) c.Item().Text(e.CompanyAddressSnapshot);
                            if (!string.IsNullOrWhiteSpace(e.CompanyPhoneSnapshot)) c.Item().Text($"Tel: {e.CompanyPhoneSnapshot}");
                            if (!string.IsNullOrWhiteSpace(e.CompanyEmailSnapshot)) c.Item().Text($"Email: {e.CompanyEmailSnapshot}");
                        });

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Klient").SemiBold();
                            c.Item().Text(e.ClientName);
                            if (!string.IsNullOrWhiteSpace(e.ClientAddress)) c.Item().Text(e.ClientAddress);
                            if (!string.IsNullOrWhiteSpace(e.ClientPhone)) c.Item().Text($"Tel: {e.ClientPhone}");
                            c.Item().Text($"Projekt: {e.ProjectName}");
                        });
                    });

                    if (materials.Any())
                    {
                        col.Item().Text("Materiały").FontSize(14).SemiBold();
                        col.Item().Element(x => LinesTable(x, materials));
                    }

                    if (services.Any())
                    {
                        col.Item().Text("Usługi").FontSize(14).SemiBold();
                        col.Item().Element(x => LinesTable(x, services));
                    }

                    col.Item().LineHorizontal(1);
                    col.Item().Text($"RAZEM NETTO: {netTotal:0.00} zł").SemiBold();
                    col.Item().Text($"RAZEM BRUTTO: {grossTotal:0.00} zł").FontSize(14).SemiBold();

                    if (!string.IsNullOrWhiteSpace(e.Notes))
                    {
                        col.Item().Text("Uwagi").SemiBold();
                        col.Item().Text(e.Notes);
                    }
                });

                page.Footer().AlignRight().Text($"Wygenerowano: {DateTime.Now:yyyy-MM-dd HH:mm}");
            });
        }).GeneratePdf();
    }

    private static void LinesTable(IContainer container, List<EstimateLine> lines)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(4);
                cols.RelativeColumn(1);
                cols.RelativeColumn(1);
                cols.RelativeColumn(1);
                cols.RelativeColumn(1);
            });

            table.Header(h =>
            {
                h.Cell().Text("Pozycja").SemiBold();
                h.Cell().Text("Ilość").SemiBold();
                h.Cell().Text("Jm").SemiBold();
                h.Cell().Text("Netto").SemiBold();
                h.Cell().Text("Brutto").SemiBold();
            });

            foreach (var l in lines)
            {
                table.Cell().Text(l.NameSnapshot);
                table.Cell().Text($"{l.Quantity:0.##}");
                table.Cell().Text(l.UnitSnapshot);
                table.Cell().Text($"{l.NetTotal:0.00}");
                table.Cell().Text($"{l.GrossTotal:0.00}");
            }
        });
    }
}
