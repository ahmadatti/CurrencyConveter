using System;
using System.IO;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public abstract class RateFileReader : IRateReader
    {
        public abstract string Extension { get; }

        protected abstract DailyRates Parse(string content);

        public DailyRates Read(string path)
        {
            string content;
            try
            {
                content = File.ReadAllText(path);
            }
            catch (Exception ex)
            {
                if (ex is IOException || ex is UnauthorizedAccessException)
                    throw new InvalidDataException("تعذر فتح الملف.", ex);
                throw;
            }

            DailyRates day = Parse(content);
            Validate(day);
            return day;
        }

        private void Validate(DailyRates day)
        {
            if (day.BaseCurrency != "USD")
                throw new InvalidDataException("العملة المرجعية يجب أن تكون USD.");

            foreach (string code in day.GetCodes())
            {
                if (code.Length != 3 || !code.All(c => c >= 'A' && c <= 'Z'))
                    throw new InvalidDataException("رمز العملة غير صحيح: " + code);

                if (day.GetRate(code) <= 0)
                    throw new InvalidDataException("سعر العملة " + code + " يجب أن يكون أكبر من صفر.");
            }

            if (!day.Contains("USD") || day.GetRate("USD") != 1)
                throw new InvalidDataException("يجب أن يحتوي الملف على الدولار بسعر 1.");
        }
    }
}
