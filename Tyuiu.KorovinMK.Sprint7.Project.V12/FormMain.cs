using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Tyuiu.KorovinMK.Sprint7.Project.V12.Lib;
namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    public partial class FormMain_KMK : Form
    {
        private readonly DataService dataService_KMK = new DataService();
        private List<Computer> allComputers_KMK = new List<Computer>();
        private string computersPath_KMK = Path.Combine(Application.StartupPath, "computers.csv");
        public FormMain_KMK()
        {
            InitializeComponent();
        }
        private void ShowComputers(List<Computer> list)
        {
            dataGridViewComputers_KMK.AutoGenerateColumns = false;
            dataGridViewComputers_KMK.DataSource = null;
            dataGridViewComputers_KMK.DataSource = list;
        }
        private void LoadComputersFormFile(string path)
        {
            try
            {
                allComputers_KMK = dataService_KMK.LoadComputers(path);
                computersPath_KMK = path;
                ShowComputers(allComputers_KMK);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Нет доступа к файлу",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось прочитать файл",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка в файле данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridViewComputers_KMK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormMain_KMK_Load(object sender, EventArgs e)
        {


        }

        private void toolStripMain_KMK_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButtonOpenFile_KMK_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Открыть файл данных";
                dialog.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadComputersFormFile(dialog.FileName);
                }
            }
        }
        private Computer? GetSelectedComputer()
        {
            return dataGridViewComputers_KMK.CurrentRow?.DataBoundItem as Computer;
        }

        private void toolStripButtonAddComputer_KMK_Click(object sender, EventArgs e)
        {
            using (var form = new FormEditComputer_KMK())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    allComputers_KMK.Add(form.Result);
                    ShowComputers(allComputers_KMK);
                }
            }

        }

        private void toolStripButtonEditComputer_KMK_Click(object sender, EventArgs e)
        {
            Computer? selected = GetSelectedComputer();
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите строку в таблице.", "Изменение записи",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new FormEditComputer_KMK(selected))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Computer r = form.Result;
                    selected.Firm = r.Firm;
                    selected.Cpu = r.Cpu;
                    selected.Ghz = r.Ghz;
                    selected.Ram = r.Ram;
                    selected.Hdd = r.Hdd;
                    selected.ReleaseDate = r.ReleaseDate;
                    selected.Dealer = r.Dealer;
                    ShowComputers(allComputers_KMK);
                }

            }

        }

        private void toolStripButtonDeleteComputer_KMK_Click(object sender, EventArgs e)
        {
            Computer? selected = GetSelectedComputer();
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите строку в таблице.", "Изменение записи",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
        "Удалить запись «" + selected.Firm + " " + selected.Cpu + "»?",
        "Удаление записи",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                allComputers_KMK.Remove(selected);
                ShowComputers(allComputers_KMK);
            }

        }

        private bool SaveComputersToFile(string path)
        {
            try
            {
                dataService_KMK.SaveComputers(path, allComputers_KMK);
                computersPath_KMK = path;
                toolStripStatusLabelInfo_KMK.Text = "Сохранено: " + path;
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось сохранить файл",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Нет доступа для записи",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void toolStripButtonSaveFile_KMK_Click(object sender, EventArgs e)
        {
            SaveComputersToFile(computersPath_KMK);
        }
        private void toolStripButtonSaveFileAs_KMK_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить файл данных";
                dialog.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
                dialog.DefaultExt = "csv";
                dialog.InitialDirectory = Path.GetDirectoryName(computersPath_KMK);
                dialog.FileName = Path.GetFileName(computersPath_KMK);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    SaveComputersToFile(dialog.FileName);
                }
            }
        }
    }
}

