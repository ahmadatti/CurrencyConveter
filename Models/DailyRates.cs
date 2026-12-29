using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverter.Models
{
    public class DailyRates
    {
        private readonly Dictionary<string, decimal> rates;

        public DailyRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            Date = date.Date;
            BaseCurrency = baseCurrency;
            this.rates = new Dictionary<string, decimal>(rates);
        }

        public DateTime Date { get; private set; }

        public string BaseCurrency { get; private set; }

        public int Count
        {
            get { return rates.Count; }
        }

        public List<string> GetCodes()
        {
            return rates.Keys.ToList();
        }

        public bool Contains(string code)
        {
            return code != null && rates.ContainsKey(code);
        }

        public decimal GetRate(string code)
        {
            if (!Contains(code))
                throw new ArgumentException("العملة " + code + " غير موجودة في أسعار هذا اليوم.");

            return rates[code];
        }

        public List<CurrencyRow> ToRows()
        {
            List<CurrencyRow> rows = new List<CurrencyRow>();
            foreach (KeyValuePair<string, decimal> item in rates)
                rows.Add(new CurrencyRow(item.Key, CurrencyNames.GetName(item.Key), item.Value));

            return rows;
        }
    }
}
