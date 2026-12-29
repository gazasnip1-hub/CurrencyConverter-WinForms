using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public interface IConverter
{
    decimal Convert(decimal amount, string from, string to, RateFile rates);
}

public sealed class CurrencyConverterService : IConverter
{
    public decimal Convert(decimal amount, string from, string to, RateFile rates)
    {
        if (amount < 0) throw new ArgumentException("المبلغ يجب ألا يكون سالباً.");
        if (!rates.Rates.TryGetValue(from, out var fromRate) || !rates.Rates.TryGetValue(to, out var toRate))
            throw new ArgumentException("العملة غير متاحة في ملف الأسعار.");
        if (fromRate == 0) throw new DivideByZeroException("سعر العملة المصدر لا يمكن أن يساوي صفراً.");
        return amount * (toRate / fromRate);
    }
}
