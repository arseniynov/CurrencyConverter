using System;
using System.Collections.Generic;
using System.Text;

namespace CurrencyConverterWinForms
{
    public class ApiRates
    {
        // Базовые курсы относительно USD для надежной оффлайн-работы
        private Dictionary<string, double> _rates = new Dictionary<string, double>
        {
            { "USD", 1.0 },
            { "RUB", 82.52 },
            { "EUR", 0.92 },
            { "CNY", 6.67 } // новая валюта
        };

        public double GetRate(string currencyCode)
        {
            if (_rates.ContainsKey(currencyCode))
                return _rates[currencyCode];
            return 1.0;
        }
    }
}