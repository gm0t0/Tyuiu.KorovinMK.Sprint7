
using System.Globalization;
using System.Text;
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
        private List<Computer> CreateSample()
        {
            return new List<Computer>
        {
            new Computer { Firm = "Lenovo", Cpu = "Intel i5",    Ghz = 3.2, Ram = 16, Hdd = 512,  ReleaseDate = new DateTime(2023, 3, 12),  Dealer = "DNS" },
            new Computer { Firm = "HP",     Cpu = "AMD Ryzen 5", Ghz = 3.6, Ram = 8,  Hdd = 1000, ReleaseDate = new DateTime(2022, 9, 5),   Dealer = "Citilink" },
            new Computer { Firm = "ASUS",   Cpu = "Intel i7",    Ghz = 4.1, Ram = 32, Hdd = 1000, ReleaseDate = new DateTime(2024, 1, 21),  Dealer = "DNS" },
            new Computer { Firm = "Dell",   Cpu = "Intel i3",    Ghz = 2.9, Ram = 8,  Hdd = 256,  ReleaseDate = new DateTime(2021, 6, 17),  Dealer = "Citilink" },
            new Computer { Firm = "Acer",   Cpu = "AMD Ryzen 7", Ghz = 3.8, Ram = 16, Hdd = 512,  ReleaseDate = new DateTime(2023, 11, 30), Dealer = "DNS" }
        };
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

        [TestMethod]
        public void SaveComputers_WritesHeaderAndOneLinePerComputer()
        {
            string path = Path.GetTempFileName();
            try
            {
                var ds = new DataService();
                ds.SaveComputers(path, new List<Computer> { CreateValidComputer() });

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);

                Assert.AreEqual(2, lines.Length);
                Assert.AreEqual("firm;cpu;ghz;ram;hdd;date;dealer", lines[0]);
                Assert.AreEqual("ASUS;Intel i7;4.1;32;1000;2024-01-21;DNS", lines[1]);
            }
            finally
            {
                File.Delete(path);
            }
        }
        [TestMethod]
        public void SaveAndLoad_Computers_ReturnsSameData()
        {
            string path = Path.GetTempFileName();
            try
            {
                var ds = new DataService();
                var source = new List<Computer>
                {
                    CreateValidComputer(),
                    new Computer
                    {
                        Firm = "Dell", Cpu = "Intel i3", Ghz = 2.9, Ram = 8, Hdd = 256,
                        ReleaseDate = new DateTime(2021, 6, 17), Dealer = "Citilink"
                    }
                };

                ds.SaveComputers(path, source);
                List<Computer> loaded = ds.LoadComputers(path);

                Assert.AreEqual(2, loaded.Count);
                for (int i = 0; i < source.Count; i++)
                {
                    Assert.AreEqual(source[i].Firm, loaded[i].Firm);
                    Assert.AreEqual(source[i].Cpu, loaded[i].Cpu);
                    Assert.AreEqual(source[i].Ghz, loaded[i].Ghz, 0.001);
                    Assert.AreEqual(source[i].Ram, loaded[i].Ram);
                    Assert.AreEqual(source[i].Hdd, loaded[i].Hdd);
                    Assert.AreEqual(source[i].ReleaseDate, loaded[i].ReleaseDate);
                    Assert.AreEqual(source[i].Dealer, loaded[i].Dealer);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
        [TestMethod]
        public void SaveComputers_EmptyList_WritesOnlyHeader()
        {
            string path = Path.GetTempFileName();
            try
            {
                var ds = new DataService();
                ds.SaveComputers(path, new List<Computer>());

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                Assert.AreEqual(1, lines.Length);
                Assert.AreEqual(0, ds.LoadComputers(path).Count);
            }
            finally
            {
                File.Delete(path);
            }



        }
        [TestMethod]
        public void SaveComputers_SemicolonInText_IsReplacedByComma()
        {
            string path = Path.GetTempFileName();
            try
            {
                var ds = new DataService();
                Computer c = CreateValidComputer();
                c.Firm = "A;B";

                ds.SaveComputers(path, new List<Computer> { c });

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                Assert.IsTrue(lines[1].StartsWith("A,B;"));
                Assert.AreEqual(1, ds.LoadComputers(path).Count);
            }
            finally
            {
                File.Delete(path);
            }
        }
        [TestMethod]
        public void SaveComputers_RussianCulture_StillUsesDotInNumbers()
        {
            CultureInfo oldCulture = CultureInfo.CurrentCulture;
            string path = Path.GetTempFileName();
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

                var ds = new DataService();
                ds.SaveComputers(path, new List<Computer> { CreateValidComputer() });

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                Assert.IsTrue(lines[1].Contains("4.1"));
                Assert.IsFalse(lines[1].Contains("4,1"));
            }
            finally
            {
                CultureInfo.CurrentCulture = oldCulture;
                File.Delete(path);
            }
        }
        [TestMethod]
        public void Sort_ByRamAscending_ReturnsSortedList()
        {
            var ds = new DataService();

            List<Computer> computers = new List<Computer>
            {
                CreateValidComputer(),
                new Computer
                {
                    Firm = "Acer",
                    Cpu = "Intel i5",
                    Ghz = 2.8,
                    Ram = 8,
                    Hdd = 256,
                    ReleaseDate = new DateTime(2022, 3, 15),
                    Dealer = "MVideo"
                },
                new Computer
                {
                    Firm = "MSI",
                    Cpu = "AMD Ryzen 5",
                    Ghz = 3.6,
                    Ram = 16,
                    Hdd = 512,
                    ReleaseDate = new DateTime(2023, 5, 10),
                    Dealer = "Citilink"
                }
            };

            List<Computer> result = ds.Sort(computers, "Ram", true);

            Assert.AreEqual(8, result[0].Ram);
            Assert.AreEqual(16, result[1].Ram);
            Assert.AreEqual(32, result[2].Ram);
        }
        [TestMethod]
        public void Sort_ByRamDescending_ReturnsSortedList()
        {
            var ds = new DataService();

            List<Computer> computers = new List<Computer>
            {
                CreateValidComputer(),
                new Computer
                {
                    Firm = "Acer",
                    Cpu = "Intel i5",
                    Ghz = 2.8,
                    Ram = 8,
                    Hdd = 256,
                    ReleaseDate = new DateTime(2022, 3, 15),
                    Dealer = "MVideo"
                },
                new Computer
                {
                    Firm = "MSI",
                    Cpu = "AMD Ryzen 5",
                    Ghz = 3.6,
                    Ram = 16,
                    Hdd = 512,
                    ReleaseDate = new DateTime(2023, 5, 10),
                    Dealer = "Citilink"
                }
            };

            List<Computer> result = ds.Sort(computers, "Ram", false);

            Assert.AreEqual(32, result[0].Ram);
            Assert.AreEqual(16, result[1].Ram);
            Assert.AreEqual(8, result[2].Ram);
        }
        [TestMethod]
        public void GetFirmNames_ReturnsUniqueSortedNames()
        {
            var list = CreateSample();
            list.Add(new Computer { Firm = "HP", Cpu = "x", Ghz = 1, Ram = 1, Hdd = 1 });   // повтор

            var names = new DataService().GetFirmNames(list);

            CollectionAssert.AreEqual(new List<string> { "Acer", "ASUS", "Dell", "HP", "Lenovo" }, names);
        }
        [TestMethod]
        public void Sort_InvalidColumn_ThrowsArgumentException()
        {
            var ds = new DataService();

            List<Computer> computers = new List<Computer>
            {
                CreateValidComputer()
            };

            Assert.ThrowsExactly<ArgumentException>(
                () => ds.Sort(computers, "Color", true)
            );
        }
        [TestMethod]
        public void GetRamHistogram_CountsEachSize()
        {
            var h = new DataService().GetRamHistogram(CreateSample());

            Assert.AreEqual(3, h.Count);
            Assert.AreEqual(2, h[8]);
            Assert.AreEqual(2, h[16]);
            Assert.AreEqual(1, h[32]);
        }
        [TestMethod]
        public void GetRamHistogram_EmptyList_ReturnsEmptyDictionary()
        {
            var h = new DataService().GetRamHistogram(new List<Computer>());

            Assert.AreEqual(0, h.Count);
        }
    }
}

