using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public interface IRateRepository
{
    void LoadAll();
    IReadOnlyList<RateFile> GetAll();
    RateFile? GetByDate(string date);
    RateFile? GetLatest();
    void ImportFiles(IEnumerable<string> paths);
}
