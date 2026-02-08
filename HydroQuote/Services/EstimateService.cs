using HydroQuote.Data;
using HydroQuote.Models;
using Microsoft.EntityFrameworkCore;

namespace HydroQuote.Services;

public class EstimateService
{
    private readonly AppDbContext _db;

    public EstimateService(AppDbContext db)
    {
        _db = db;
    }

    // Get-or-create profilu firmy (Id = 1)
    public async Task<CompanyProfile> GetCompanyAsync()
    {
        var c = await _db.CompanyProfiles.FirstOrDefaultAsync(x => x.Id == 1);

        if (c is not null)
            return c;

        c = new CompanyProfile
        {
            Id = 1,
            CompanyName = "",
            Phone = "",
            Email = "",
            Address = "",
            UpdatedAtUtc = DateTime.UtcNow
        };

        _db.CompanyProfiles.Add(c);
        await _db.SaveChangesAsync();

        return c;
    }

    public async Task SaveCompanyAsync(CompanyProfile profile)
    {
        var c = await _db.CompanyProfiles.FirstOrDefaultAsync(x => x.Id == 1);

        if (c is null)
        {
            c = new CompanyProfile { Id = 1 };
            _db.CompanyProfiles.Add(c);
        }

        c.CompanyName = profile.CompanyName;
        c.Phone = profile.Phone;
        c.Email = profile.Email;
        c.Address = profile.Address;
        c.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    // Numer wyceny
    public async Task<string> NextEstimateNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"WYC/{year}/";

        var last = await _db.Estimates
            .Where(x => x.Number.StartsWith(prefix))
            .OrderByDescending(x => x.Id)
            .Select(x => x.Number)
            .FirstOrDefaultAsync();

        var next = 1;
        if (!string.IsNullOrWhiteSpace(last))
        {
            var parts = last.Split('/');
            if (parts.Length == 3 && int.TryParse(parts[2], out var seq))
                next = seq + 1;
        }

        return prefix + next.ToString("0000");
    }

    // Zapis wyceny (z snapshotem firmy)
    public async Task<int> CreateEstimateAsync(Estimate e)
    {
        var company = await GetCompanyAsync();

        e.CompanyNameSnapshot = company.CompanyName;
        e.CompanyPhoneSnapshot = company.Phone;
        e.CompanyEmailSnapshot = company.Email;
        e.CompanyAddressSnapshot = company.Address;

        _db.Estimates.Add(e);
        await _db.SaveChangesAsync();
        return e.Id;
    }

    public Task<Estimate?> GetEstimateAsync(int id)
    {
        return _db.Estimates
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Estimate>> GetLatestEstimatesAsync(int take = 50)
    {
        return await _db.Estimates
            .OrderByDescending(x => x.Id)
            .Take(take)
            .ToListAsync();
    }

    public async Task<int?> DuplicateEstimateAsync(int id)
    {
        var src = await GetEstimateAsync(id);
        if (src is null) return null;

        var number = await NextEstimateNumberAsync();

        var copy = new Estimate
        {
            Number = number,
            ProjectName = src.ProjectName,
            ClientName = src.ClientName,
            ClientAddress = src.ClientAddress,
            ClientPhone = src.ClientPhone,
            Notes = src.Notes,

            CompanyNameSnapshot = src.CompanyNameSnapshot,
            CompanyPhoneSnapshot = src.CompanyPhoneSnapshot,
            CompanyEmailSnapshot = src.CompanyEmailSnapshot,
            CompanyAddressSnapshot = src.CompanyAddressSnapshot,

            Lines = src.Lines.Select(l => new EstimateLine
            {
                Type = l.Type,
                NameSnapshot = l.NameSnapshot,
                UnitSnapshot = l.UnitSnapshot,
                Quantity = l.Quantity,
                NetUnitPrice = l.NetUnitPrice,
                VatRate = l.VatRate
            }).ToList()
        };

        _db.Estimates.Add(copy);
        await _db.SaveChangesAsync();
        return copy.Id;
    }


}
