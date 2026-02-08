using System.ComponentModel.DataAnnotations;

namespace HydroQuote.Models;

public class Estimate
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Number { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(200)]
    public string ProjectName { get; set; } = "";

    [Required, MaxLength(200)]
    public string ClientName { get; set; } = "";

    [MaxLength(400)]
    public string ClientAddress { get; set; } = "";

    [MaxLength(50)]
    public string ClientPhone { get; set; } = "";

    [MaxLength(500)]
    public string Notes { get; set; } = "";

    // snapshot firmy
    [MaxLength(200)]
    public string CompanyNameSnapshot { get; set; } = "";
    [MaxLength(50)]
    public string CompanyPhoneSnapshot { get; set; } = "";
    [MaxLength(200)]
    public string CompanyEmailSnapshot { get; set; } = "";
    [MaxLength(400)]
    public string CompanyAddressSnapshot { get; set; } = "";

    public List<EstimateLine> Lines { get; set; } = new();
}
