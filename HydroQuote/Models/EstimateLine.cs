using System.ComponentModel.DataAnnotations;

namespace HydroQuote.Models;

public class EstimateLine
{
    public int Id { get; set; }

    public int EstimateId { get; set; }
    public Estimate? Estimate { get; set; }

    public PriceItemType Type { get; set; }

    [Required, MaxLength(200)]
    public string NameSnapshot { get; set; } = "";

    [Required, MaxLength(50)]
    public string UnitSnapshot { get; set; } = "szt";

    public decimal Quantity { get; set; } = 1m;

    public decimal NetUnitPrice { get; set; }
    public decimal VatRate { get; set; } = 23m;

    public decimal NetTotal => Math.Round(Quantity * NetUnitPrice, 2);
    public decimal GrossTotal => Math.Round(NetTotal * (1 + VatRate / 100m), 2);
}
