namespace CurrencyConverter.Models
{
    public class CurrencyRow
    {
        public CurrencyRow(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }

        public string Code { get; private set; }

        public string Name { get; private set; }

        public decimal Rate { get; private set; }
    }
}
