using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface IRateReader
    {
        string Extension { get; }

        DailyRates Read(string path);
    }
}
