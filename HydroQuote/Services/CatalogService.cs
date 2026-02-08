using HydroQuote.Data;
using HydroQuote.Models;
using Microsoft.EntityFrameworkCore;
using HydroQuote.Utils;




namespace HydroQuote.Services;

public class CatalogService
{
    private readonly AppDbContext _db;
    public CatalogService(AppDbContext db) => _db = db;

    public async Task<List<PriceItem>> SearchAsync(string q, PriceItemType? type, bool includeBuiltIn, bool includeUser)
    {
        q = (q ?? "").Trim();
        var query = _db.PriceItems.AsQueryable();

        if (type.HasValue)
            query = query.Where(x => x.Type == type.Value);

        query = query.Where(x =>
            (includeBuiltIn && x.Source == PriceSource.BuiltIn) ||
            (includeUser && x.Source == PriceSource.User));

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.Name.Contains(q));

        return await query
            .OrderByDescending(x => x.IsFavorite)
            .ThenBy(x => x.Name)
            .Take(300)
            .ToListAsync();



    }

    public async Task AddUserItemAsync(PriceItem item)
    {
        item.Source = PriceSource.User;
        item.CreatedAtUtc = DateTime.UtcNow;

        // NORMALIZACJA
        item.NormalizedName = NameNormalizer.Normalize(item.Name);

        _db.PriceItems.Add(item);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteUserItemAsync(int id)
    {
        var item = await _db.PriceItems.FirstOrDefaultAsync(x => x.Id == id && x.Source == PriceSource.User);
        if (item is null) return;
        item.NormalizedName = NameNormalizer.Normalize(item.Name);
        _db.PriceItems.Remove(item);
        await _db.SaveChangesAsync();
    }

    public async Task<PriceItem?> GetUserItemByIdAsync(int id)
    {
        return await _db.PriceItems
            .FirstOrDefaultAsync(x => x.Id == id && x.Source == PriceSource.User);
    }

    public async Task UpdateUserItemAsync(PriceItem item)
    {
        var existing = await _db.PriceItems
            .FirstOrDefaultAsync(x => x.Id == item.Id && x.Source == PriceSource.User);

        if (existing is null)
            return;

        existing.Type = item.Type;
        existing.Name = item.Name;
        existing.Unit = item.Unit;
        existing.DefaultNetPrice = item.DefaultNetPrice;
        existing.VatRate = item.VatRate;
        existing.IsFavorite = item.IsFavorite;
        existing.NormalizedName = NameNormalizer.Normalize(existing.Name);

        await _db.SaveChangesAsync();
    }
    public async Task<(int inserted, int updated)> UpsertUserItemsAsync(IEnumerable<PriceItem> incoming)
    {
        int inserted = 0, updated = 0;

        foreach (var item in incoming)
        {
            item.Source = PriceSource.User;

            // Klucz MVP: Source + Type + Name + Unit
            var existing = await _db.PriceItems.FirstOrDefaultAsync(x =>
                x.Source == PriceSource.User &&
                x.Type == item.Type &&
                x.Name == item.Name &&
                x.Unit == item.Unit);

            if (existing is null)
            {
                _db.PriceItems.Add(item);
                inserted++;
            }
            else
            {
                existing.DefaultNetPrice = item.DefaultNetPrice;
                existing.VatRate = item.VatRate;
                updated++;
            }
        }

        await _db.SaveChangesAsync();
        return (inserted, updated);
    }


}
