using Microsoft.EntityFrameworkCore;
using TaxCalculator.Core.Enums;
using TaxCalculator.Core.Models;

namespace TaxCalculator.Data;

public sealed class TaxCalculatorDbContext : DbContext
{
    public TaxCalculatorDbContext(DbContextOptions<TaxCalculatorDbContext> options) : base(options)
    {
    }

    public DbSet<TaxScenario> TaxScenarios => Set<TaxScenario>();
    public DbSet<TaxRegimeCalculation> TaxRegimeCalculations => Set<TaxRegimeCalculation>();
    public DbSet<RegimeComparison> RegimeComparisons => Set<RegimeComparison>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaxScenario>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200);
            entity.Property(x => x.SelectedRegime).HasConversion<string>();
            entity.HasMany(x => x.RegimeCalculations).WithOne(x => x.TaxScenario).HasForeignKey(x => x.TaxScenarioId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.RegimeComparison).WithOne(x => x.TaxScenario).HasForeignKey<RegimeComparison>(x => x.TaxScenarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaxRegimeCalculation>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RegimeType).HasConversion<string>();
        });

        modelBuilder.Entity<RegimeComparison>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecommendedRegime).HasConversion<string>();
        });

        base.OnModelCreating(modelBuilder);
    }
}
