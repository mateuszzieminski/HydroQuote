using HydroQuote.Models;
using Microsoft.EntityFrameworkCore;

namespace HydroQuote.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PriceItem> PriceItems => Set<PriceItem>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<Estimate> Estimates => Set<Estimate>();
    public DbSet<EstimateLine> EstimateLines => Set<EstimateLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Estimate>()
            .HasMany(e => e.Lines)
            .WithOne(l => l.Estimate!)
            .HasForeignKey(l => l.EstimateId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<PriceItem>()
            .Property(x => x.NormalizedName)
            .HasMaxLength(300);

        modelBuilder.Entity<PriceItem>()
            .Property(x => x.Category)
            .HasMaxLength(200);

        modelBuilder.Entity<PriceItem>()
            .HasIndex(x => new { x.Type, x.NormalizedName })
            .IsUnique();


    }
}
