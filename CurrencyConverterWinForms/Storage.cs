using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace CurrencyConverterWinForms
{
    public class Storage
    {
        private string _filePath = "history.txt";

        public void Save(string record)
        {
            try
            {
                File.AppendAllText(_filePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {record}\r\n");
        }
            catch { }
        }

        public string[] Load()
        {
            if (File.Exists(_filePath))
                return File.ReadAllLines(_filePath);
            return new string[0];
        }
    }
}