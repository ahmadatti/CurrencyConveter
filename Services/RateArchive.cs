using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class RateArchive
    {
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();
        private readonly IRateReader reader;
        private readonly string folder;

        public RateArchive(IRateReader reader, string folder)
        {
            this.reader = reader;
            this.folder = folder;
        }

        public bool IsEmpty
        {
            get { return days.Count == 0; }
        }

        public DailyRates Latest
        {
            get { return IsEmpty ? null : days.Values[days.Count - 1]; }
        }

        public List<string> LoadFolder()
        {
            List<string> errors = new List<string>();
            days.Clear();

            if (!Directory.Exists(folder))
            {
                errors.Add("مجلد ملفات الأسعار Data غير موجود.");
                return errors;
            }

            foreach (string path in Directory.GetFiles(folder, "*" + reader.Extension))
            {
                try
                {
                    DailyRates day = reader.Read(path);
                    days[day.Date] = day;
                }
                catch (InvalidDataException ex)
                {
                    errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }

            return errors;
        }

        public DailyRates ReadFile(string path)
        {
            return reader.Read(path);
        }

        public void Import(string path, DailyRates day)
        {
            Directory.CreateDirectory(folder);
            string name = day.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + reader.Extension;
            string target = Path.Combine(folder, name);

            if (!string.Equals(Path.GetFullPath(path), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
                File.Copy(path, target, true);

            days[day.Date] = day;
        }

        public bool HasDate(DateTime date)
        {
            return days.ContainsKey(date.Date);
        }

        public DailyRates GetDay(DateTime date)
        {
            DailyRates day;
            return days.TryGetValue(date.Date, out day) ? day : null;
        }

        public List<DateTime> GetDates()
        {
            return days.Keys.ToList();
        }

        public List<string> GetAllCodes()
        {
            return days.Values.SelectMany(d => d.GetCodes()).Distinct().ToList();
        }

        public List<RatePoint> GetHistory(string code, DateTime from, DateTime to)
        {
            List<RatePoint> points = new List<RatePoint>();
            foreach (DailyRates day in days.Values)
            {
                if (day.Date >= from.Date && day.Date <= to.Date && day.Contains(code))
                    points.Add(new RatePoint(day.Date, day.GetRate(code)));
            }

            return points;
        }
    }
}
