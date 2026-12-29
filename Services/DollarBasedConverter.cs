using System;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class DollarBasedConverter : ICurrencyConverter
    {
        public decimal GetExchangeRate(DailyRates day, string from, string to)
        {
            if (day == null)
                throw new ArgumentException("لا توجد أسعار متاحة للتحويل.");

            return day.GetRate(to) / day.GetRate(from);
        }

        public decimal Convert(DailyRates day, string from, string to, decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ يجب ألا يكون سالباً.");

            return amount * GetExchangeRate(day, from, to);
        }
    }
}
