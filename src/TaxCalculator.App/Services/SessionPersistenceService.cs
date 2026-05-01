using System.IO;
using System.Text.Json;
using TaxCalculator.Core.Models;

namespace TaxCalculator.App.Services;

public sealed class SessionPersistenceService
{
    private readonly string _sessionFilePath;

    public SessionPersistenceService()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TaxCalculatorIndia");
        Directory.CreateDirectory(folder);
        _sessionFilePath = Path.Combine(folder, "last-scenario.json");
    }

    public async Task SaveScenarioAsync(TaxScenario scenario)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(scenario, options);
        await File.WriteAllTextAsync(_sessionFilePath, json);
    }

    public async Task<TaxScenario?> LoadScenarioAsync()
    {
        if (!File.Exists(_sessionFilePath))
        {
            return null;
        }

        var json = await File.ReadAllTextAsync(_sessionFilePath);
        return JsonSerializer.Deserialize<TaxScenario>(json);
    }
}
