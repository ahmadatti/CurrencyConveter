using System;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class JsonRateReader : RateFileReader
    {
        public override string Extension
        {
            get { return ".json"; }
        }

        protected override DailyRates Parse(string content)
        {
            JsonRateFile file;
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                file = serializer.Deserialize<JsonRateFile>(content);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("محتوى الملف ليس بصيغة JSON المطلوبة.", ex);
            }

            if (file == null || file.rates == null || file.rates.Count == 0)
                throw new InvalidDataException("الملف لا يحتوي على أسعار.");

            DateTime date;
            if (!DateTime.TryParseExact(file.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new InvalidDataException("التاريخ غير صحيح، الصيغة المطلوبة yyyy-MM-dd.");

            return new DailyRates(date, file.@base, file.rates);
        }
    }
}
