using System.ComponentModel.DataAnnotations;

namespace HydroQuote.Models;

public class PriceItem
{
    public int Id { get; set; }

    public PriceItemType Type { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = "";
    public string NormalizedName { get; set; } = "";

    public string Category { get; set; } = "";

    [Required, MaxLength(50)]
    public string Unit { get; set; } = "szt";

    public decimal DefaultNetPrice { get; set; }

    public decimal VatRate { get; set; } = 23m;

    public PriceSource Source { get; set; } = PriceSource.User;

    public bool IsFavorite { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
