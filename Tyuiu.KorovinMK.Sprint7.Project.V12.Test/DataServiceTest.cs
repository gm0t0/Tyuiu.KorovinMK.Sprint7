using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KorovinMK.Sprint7.Project.V12.Lib;
namespace Tyuiu.KorovinMK.Sprint7.Project.V12.Test
{
    
    [TestClass]
    
    public sealed class DataServiceTest
    {
        private string CreateTempCsv(params string[] lines)
        {
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, lines);
            return path;
        }
        private Computer CreateValidComputer()
        {
            return new Computer
            {
                Firm = "ASUS",
                Cpu = "Intel i7",
                Ghz = 4.1,
                Ram = 32,
                Hdd = 1000,
                ReleaseDate = new DateTime(2024, 1, 21),
                Dealer = "DNS"
            };
        }
        [TestMethod]

        public void LoadComputers_ValidFile_ReturnsAllRecords()
        {
            string path = CreateTempCsv(
                "firm;cpu;ghz;ram;hdd;date;dealer",
                "ASUS;Intel i7;4.1;32;1000;2024-01-21;DNS",
                "Acer;AMD Ryzen 7;3.8;16;512;2023-11-30;Citilink");
            try
            {
                var ds = new DataService();
                List<Computer> result = ds.LoadComputers(path);

                Assert.AreEqual(2, result.Count);
                Assert.AreEqual("ASUS", result[0].Firm);
                Assert.AreEqual("Intel i7", result[0].Cpu);
                Assert.AreEqual(4.1, result[0].Ghz, 0.001);
                Assert.AreEqual(32, result[0].Ram);
                Assert.AreEqual(1000, result[0].Hdd);
                Assert.AreEqual(new DateTime(2024, 1, 21), result[0].ReleaseDate);
                Assert.AreEqual("DNS", result[0].Dealer);
                Assert.AreEqual("Acer", result[1].Firm);
            }
            finally
            {
                File.Delete(path);
            }
        }
        [TestMethod]
        public void LoadComputers_EmptyLineAtEnd_IsSkipped()
        {
            string path = CreateTempCsv(
                "firm;cpu;ghz;ram;hdd;date;dealer",
                "ASUS;Intel i7;4.1;32;1000;2024-01-21;DNS",
                "");
            try
            {
                var result = new DataService().LoadComputers(path);
                Assert.AreEqual(1, result.Count);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadComputers_OnlyHeader_ReturnsEmptyList()
        {
            string path = CreateTempCsv("firm;cpu;ghz;ram;hdd;date;dealer");
            try
            {
                var result = new DataService().LoadComputers(path);
                Assert.AreEqual(0, result.Count);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadComputers_WrongFieldCount_ThrowsFormatExceptionWithLineNumber()
        {
            string path = CreateTempCsv(
                "firm;cpu;ghz;ram;hdd;date;dealer",
                "ASUS;Intel i7;4.1");
            try
            {
                var ds = new DataService();
                var ex = Assert.ThrowsExactly<FormatException>(() => ds.LoadComputers(path));
                Assert.IsTrue(ex.Message.Contains("Строка 2"));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadComputers_LettersInsteadOfNumber_ThrowsFormatException()
        {
            string path = CreateTempCsv(
                "firm;cpu;ghz;ram;hdd;date;dealer",
                "ASUS;Intel i7;4.1;много;1000;2024-01-21;DNS");
            try
            {
                var ds = new DataService();
                Assert.ThrowsExactly<FormatException>(() => ds.LoadComputers(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadComputers_BadDate_ThrowsFormatException()
        {
            string path = CreateTempCsv(
                "firm;cpu;ghz;ram;hdd;date;dealer",
                "ASUS;Intel i7;4.1;32;1000;21.01.2024;DNS");
            try
            {
                var ds = new DataService();
                Assert.ThrowsExactly<FormatException>(() => ds.LoadComputers(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadComputers_FileNotFound_ThrowsFileNotFoundException()
        {
            var ds = new DataService();
            Assert.ThrowsExactly<FileNotFoundException>(() => ds.LoadComputers("no_such_file.csv"));
        }
        [TestMethod]

        public void GetComputerError_ValidComputer_ReturnsNull()
        { 
            var ds = new DataService();

            string? error = ds.GetComputerError(CreateValidComputer());

            Assert.IsNull(error);
        }
        [TestMethod]
        public void GetComputerError_EmptyFirm_ReturnsMessage()
        {
            var ds = new DataService();
            Computer c = CreateValidComputer();
            c.Firm = "   ";

            string? error = ds.GetComputerError(c);

            Assert.IsNotNull(error);
        }
        [TestMethod]
        public void GetComputerError_SemicolonInCpu_ReturnsMessage()
        {
            var ds = new DataService();
            Computer c = CreateValidComputer();
            c.Cpu = "Intel; i7";

            string? error = ds.GetComputerError(c);

            Assert.IsNotNull(error);
        }
        [TestMethod]
        public void GetComputerError_ZeroRam_ReturnsMessage()
        {
            var ds = new DataService();
            Computer c = CreateValidComputer();
            c.Ram = 0;

            string? error = ds.GetComputerError(c);

            Assert.IsNotNull(error);
        }


        }
}
