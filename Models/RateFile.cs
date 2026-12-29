namespace CurrencyConverter.Models;

public sealed class RateFile
{
    public string Date { get; set; } = "";
    public string Base { get; set; } = "USD";
    public Dictionary<string, decimal> Rates { get; set; } = new();
}
