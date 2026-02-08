using System.ComponentModel.DataAnnotations;

namespace HydroQuote.Models;

public class CompanyProfile
{
    public int Id { get; set; } // zawsze 1 rekord

    [Required, MaxLength(200)]
    public string CompanyName { get; set; } = "";

    [MaxLength(50)]
    public string Phone { get; set; } = "";

    [MaxLength(200)]
    public string Email { get; set; } = "";

    [MaxLength(400)]
    public string Address { get; set; } = "";

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
