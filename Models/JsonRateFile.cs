using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class JsonRateFile
    {
        public string date { get; set; }

        public string @base { get; set; }

        public Dictionary<string, decimal> rates { get; set; }
    }
}
