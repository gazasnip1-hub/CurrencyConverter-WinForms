using System.Text.Json;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public sealed class JsonRateRepository : IRateRepository
{
    private readonly SortedDictionary<DateTime, RateFile> _archive = new();
    private readonly string _dataFolder;

    public JsonRateRepository(string? dataFolder = null)
    {
        _dataFolder = dataFolder ?? Path.Combine(AppContext.BaseDirectory, "Data");
    }

    public void LoadAll()
    {
        _archive.Clear();
        if (!Directory.Exists(_dataFolder)) return;
        foreach (var path in Directory.GetFiles(_dataFolder, "*.json"))
            TryLoad(path);
    }

    public void ImportFiles(IEnumerable<string> paths)
    {
        Directory.CreateDirectory(_dataFolder);
        foreach (var path in paths)
        {
            var item = ReadAndValidate(path);
            var destination = Path.Combine(_dataFolder, Path.GetFileName(path));
            if (!Path.GetFullPath(path).Equals(Path.GetFullPath(destination), StringComparison.OrdinalIgnoreCase))
                File.Copy(path, destination, true);
            _archive[DateTime.ParseExact(item.Date, "yyyy-MM-dd", null)] = item;
        }
    }

    public IReadOnlyList<RateFile> GetAll() => _archive.Values.ToList();
    public RateFile? GetByDate(string date) =>
        DateTime.TryParseExact(date, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var d)
            && _archive.TryGetValue(d, out var item) ? item : null;
    public RateFile? GetLatest() => _archive.Count == 0 ? null : _archive.Last().Value;

    private void TryLoad(string path)
    {
        try
        {
            var item = ReadAndValidate(path);
            _archive[DateTime.ParseExact(item.Date, "yyyy-MM-dd", null)] = item;
        }
        catch { /* Invalid files are skipped; UI reports when no valid data exists. */ }
    }

    private static RateFile ReadAndValidate(string path)
    {
        var json = File.ReadAllText(path);
        var item = JsonSerializer.Deserialize<RateFile>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? throw new InvalidDataException("ملف JSON فارغ أو غير صالح.");
        if (!DateTime.TryParseExact(item.Date, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
            throw new InvalidDataException("صيغة التاريخ يجب أن تكون yyyy-MM-dd.");
        if (item.Base != "USD" || !item.Rates.TryGetValue("USD", out var usd) || usd != 1m)
            throw new InvalidDataException("يجب أن تكون العملة الأساسية USD وسعرها 1.");
        if (item.Rates.Count == 0 || item.Rates.Any(x => x.Value <= 0))
            throw new InvalidDataException("يجب أن تكون جميع الأسعار موجبة.");
        return item;
    }
}
