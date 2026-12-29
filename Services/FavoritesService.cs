using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = Tuple.Create(from, to);
            if (pairs.Contains(pair))
                return false;

            pairs.Add(pair);
            return true;
        }

        public void Remove(Tuple<string, string> pair)
        {
            pairs.Remove(pair);
        }

        public void Clear()
        {
            pairs.Clear();
        }

        public List<Tuple<string, string>> GetAll()
        {
            return new List<Tuple<string, string>>(pairs);
        }
    }
}
