using Microsoft.EntityFrameworkCore;
using TaxCalculator.Core.Models;

namespace TaxCalculator.Data.Repositories;

public sealed class TaxScenarioRepository
{
    private readonly TaxCalculatorDbContext _dbContext;

    public TaxScenarioRepository(TaxCalculatorDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaxScenario> AddAsync(TaxScenario scenario, CancellationToken cancellationToken = default)
    {
        _dbContext.TaxScenarios.Add(scenario);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return scenario;
    }

    public async Task<TaxScenario?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TaxScenarios
            .Include(x => x.RegimeCalculations)
            .Include(x => x.RegimeComparison)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<TaxScenario>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.TaxScenarios
            .Include(x => x.RegimeCalculations)
            .Include(x => x.RegimeComparison)
            .ToListAsync(cancellationToken);
    }
}
