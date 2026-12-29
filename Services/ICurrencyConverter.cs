using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface ICurrencyConverter
    {
        decimal GetExchangeRate(DailyRates day, string from, string to);

        decimal Convert(DailyRates day, string from, string to, decimal amount);
    }
}
