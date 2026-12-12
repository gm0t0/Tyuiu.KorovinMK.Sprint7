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

    }
}
