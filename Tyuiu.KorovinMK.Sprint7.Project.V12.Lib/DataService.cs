using System.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
namespace Tyuiu.KorovinMK.Sprint7.Project.V12.Lib
{
    public class Computer
    {
        public string Firm { get; set; }
        public string Cpu { get; set; }
        public double Ghz { get; set; }
        public int Ram { get; set; }
        public int Hdd { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Dealer { get; set; }
    }
    public class Dealer
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Note { get; set; }
    }
    public class DataService
    {

        public List<Computer> LoadComputers(string filePath)
        {
            var result = new List<Computer>();
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }
                string[] p = lines[i].Split(';');
                if (p.Length != 7)
                {
                    throw new FormatException("Строка " + (i + 1) + ": ожидается 7 полей, найдено " + p.Length + ".");
                }
                try
                {
                    var c = new Computer();
                    c.Firm = p[0];
                    c.Cpu = p[1];
                    c.Ghz = double.Parse(p[2], CultureInfo.InvariantCulture);
                    c.Ram = int.Parse(p[3], CultureInfo.InvariantCulture);
                    c.Hdd = int.Parse(p[4], CultureInfo.InvariantCulture);
                    c.ReleaseDate = DateTime.ParseExact(p[5], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    c.Dealer = p[6];
                    result.Add(c);
                }
                catch (FormatException)
                {
                    throw new FormatException("Строка " + (i + 1) + ": неверный формат числа или даты.");   
                }
            }
            return result;
        }
        public string? GetComputerError(Computer c)
        {
            if (string.IsNullOrWhiteSpace(c.Firm))
                return "Введите фирму-изготовителя.";
            if (string.IsNullOrWhiteSpace(c.Cpu))
                return "Введите тип процессора.";
            if (c.Ghz <= 0)
                return "Частота должна быть больше нуля.";
            if (c.Ram <= 0)
                return "Объём ОЗУ должен быть больше нуля.";
            if (c.Hdd <= 0)
                return "Объём диска должен быть больше нуля.";

            if (c.Firm.Contains(';') || c.Cpu.Contains(';') || (c.Dealer ?? "").Contains(';'))
                return "Символ «;» использовать нельзя.";

            return null;
        }
        public void SaveComputers(string path, List<Computer> list)
        {
            var lines = new List<string>();
            lines.Add("firm;cpu;ghz;ram;hdd;date;dealer");

            foreach (Computer c in list)
            {
                string line = string.Join(";", new string[]
                {
                    CleanField(c.Firm),
                    CleanField(c.Cpu),
                    c.Ghz.ToString(CultureInfo.InvariantCulture),
                    c.Ram.ToString(CultureInfo.InvariantCulture),
                    c.Hdd.ToString(CultureInfo.InvariantCulture),
                    c.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    CleanField(c.Dealer)
                });
                lines.Add(line);
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        private string CleanField(string? text)
        {
            if (text == null) return "";
            return text.Replace(';', ',').Replace("\r", " ").Replace("\n", " ");
        }
        public List<Computer> Search(List<Computer> list, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return list.ToList();

            string t = text.Trim().ToLower();

            return list.Where(c =>
                c.Firm != null && c.Firm.ToLower().Contains(t)
            ).ToList();
        }
        public List<Computer> Filter(List<Computer> list, string firm, int ramMin, int ramMax)
        {
            return list.Where(c =>
                (string.IsNullOrEmpty(firm) || c.Firm == firm) &&
                c.Ram >= ramMin &&
                c.Ram <= ramMax
            ).ToList();
        }
        public List<Computer> Sort( List<Computer> list, string column, bool ascending)
        {
            Func<Computer, object> key;

            switch (column)
            {
                case "Firm": key = c => c.Firm; break;
                case "Cpu": key = c => c.Cpu; break;
                case "Ghz": key = c => c.Ghz; break;
                case "Ram": key = c => c.Ram; break;
                case "Hdd": key = c => c.Hdd; break;
                case "ReleaseDate": key = c => c.ReleaseDate; break;
                case "Dealer": key = c => c.Dealer; break;

                default:
                    throw new ArgumentException($"Неизвестный столбец: {column}");
            }
                
            return ascending
                ? list.OrderBy(key).ToList()
                : list.OrderByDescending(key).ToList();
        }
        public List<string> GetFirmNames(List<Computer> list)
        {
            return list.Select(c => c.Firm)
                       .Where(f => !string.IsNullOrWhiteSpace(f))
                       .Distinct()
                       .OrderBy(f => f)
                       .ToList();
        }
        public SortedDictionary<int, int> GetRamHistogram(List<Computer> list)
        {
            var result = new SortedDictionary<int, int>();

            foreach (Computer c in list)
            {
                if (result.ContainsKey(c.Ram))
                    result[c.Ram] = result[c.Ram] + 1;
                else
                    result[c.Ram] = 1;
            }

            return result;
        }
    }
}

