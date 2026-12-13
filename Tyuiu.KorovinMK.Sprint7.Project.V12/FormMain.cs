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
    }
}

