using ClosedXML.Excel;
using HydroQuote.Models;

namespace HydroQuote.Services;

public class ExcelImportService
{
    public class ImportRow
    {
        public PriceItemType Type { get; set; }
        public string Name { get; set; } = "";
        public string Unit { get; set; } = "szt";
        public decimal NetPrice { get; set; }
        public decimal Vat { get; set; } = 23m;
    }

    public List<ImportRow> Parse(byte[] xlsxBytes)
    {
        using var ms = new MemoryStream(xlsxBytes);
        using var wb = new XLWorkbook(ms);
        var ws = wb.Worksheets.First();

        // kolumny: Type | Name | Unit | NetPrice | Vat
        var result = new List<ImportRow>();
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

        for (int r = 2; r <= lastRow; r++)
        {
            var typeStr = ws.Cell(r, 1).GetString().Trim();
            var name = ws.Cell(r, 2).GetString().Trim();
            var unit = ws.Cell(r, 3).GetString().Trim();
            var netStr = ws.Cell(r, 4).GetString().Trim();
            var vatStr = ws.Cell(r, 5).GetString().Trim();

            if (string.IsNullOrWhiteSpace(name))
                continue;

            if (string.IsNullOrWhiteSpace(unit))
                unit = "szt";

            var type = typeStr.Equals("Service", StringComparison.OrdinalIgnoreCase)
                ? PriceItemType.Service
                : PriceItemType.Material;

            decimal.TryParse(netStr.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var net);

            decimal.TryParse(vatStr.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var vat);

            result.Add(new ImportRow
            {
                Type = type,
                Name = name,
                Unit = unit,
                NetPrice = net,
                Vat = vat
            });
        }

        return result;
    }
}
