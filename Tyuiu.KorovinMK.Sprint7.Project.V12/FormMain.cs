using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Tyuiu.KorovinMK.Sprint7.Project.V12.Lib;
namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    public partial class FormMain_KMK : Form
    {
        public FormMain_KMK()
        {
            InitializeComponent();
        }
        private void dataGridViewComputers_KMK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormMain_KMK_Load(object sender, EventArgs e)
        {
            var list = new List<Computer>();

            list.Add(new Computer { Firm = "ASUS", Cpu = "Intel i7", Ghz = 4.1, Ram = 32, Hdd = 1000, ReleaseDate = new DateTime(2024, 1, 21) });
            list.Add(new Computer { Firm = "Acer", Cpu = "AMD Ryzen 7", Ghz = 3.8, Ram = 16, Hdd = 512, ReleaseDate = new DateTime(2023, 11, 30) });
            list.Add(new Computer { Firm = "Dell", Cpu = "Intel i3", Ghz = 2.9, Ram = 8, Hdd = 256, ReleaseDate = new DateTime(2021, 6, 17) });
            list.Add(new Computer { Firm = "HP", Cpu = "AMD Ryzen 5", Ghz = 3.6, Ram = 8, Hdd = 1000, ReleaseDate = new DateTime(2022, 9, 5) });
            list.Add(new Computer { Firm = "Lenovo", Cpu = "Intel i5", Ghz = 3.2, Ram = 16, Hdd = 512, ReleaseDate = new DateTime(2023, 3, 12) });

            dataGridViewComputers_KMK.AutoGenerateColumns = false;
            dataGridViewComputers_KMK.DataSource = list;

        }
    }
}

