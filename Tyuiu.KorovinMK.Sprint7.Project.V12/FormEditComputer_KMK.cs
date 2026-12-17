using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.KorovinMK.Sprint7.Project.V12.Lib;

namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    public partial class FormEditComputer_KMK : Form
    {
        private readonly DataService dataService_KMK = new DataService();

        public Computer Result { get; private set; } = new Computer();

        public FormEditComputer_KMK(Computer? existing = null)
        {
            InitializeComponent();
            if (existing == null)
            {
                Text = "Добавление компьютера";
                dateTimePickerRelease_KMK.Value = DateTime.Today;
            }
            else
            {
                Text = "Изменение компьютера";
                textBoxFirm_KMK.Text = existing.Firm;
                textBoxCpu_KMK.Text = existing.Cpu;
                numericUpDownGhz_KMK.Value = (decimal)existing.Ghz;
                numericUpDownRam_KMK.Value = existing.Ram;
                numericUpDownHdd_KMK.Value = existing.Hdd;
                dateTimePickerRelease_KMK.Value = existing.ReleaseDate;
                textBoxDealer_KMK.Text = existing.Dealer;
            }
        }

        private void textBoxCpu_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDealer_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonOk_KMK_Click(object sender, EventArgs e)
        {
            var computer = new Computer
            {
                Firm = textBoxFirm_KMK.Text.Trim(),
                Cpu = textBoxCpu_KMK.Text.Trim(),
                Ghz = (double)numericUpDownGhz_KMK.Value,
                Ram = (int)numericUpDownRam_KMK.Value,
                Hdd = (int)numericUpDownHdd_KMK.Value,
                ReleaseDate = dateTimePickerRelease_KMK.Value.Date,
                Dealer = textBoxDealer_KMK.Text.Trim()
            };
            string? error = dataService_KMK.GetComputerError(computer);
            if (error != null)
            {
                MessageBox.Show(error, "Проверьте данные",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Result = computer;
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_KMK_Click(object sender, EventArgs e)
        {

        }
    }
}
