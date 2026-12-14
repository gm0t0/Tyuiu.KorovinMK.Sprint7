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
    }
}
