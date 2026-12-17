using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Tyuiu.KorovinMK.Sprint7.Project.V12.Lib;
using System.Windows.Forms.DataVisualization.Charting;
namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    public partial class FormMain_KMK : Form
    {
        private readonly DataService dataService_KMK = new DataService();
        private List<Computer> allComputers_KMK = new List<Computer>();
        private string computersPath_KMK = Path.Combine(Application.StartupPath, "computers.csv");
        // Имена свойств класса Computer, в том же порядке, что пункты в comboBoxSortColumn_KMK
        private readonly string[] sortColumns_KMK = { "Firm", "Cpu", "Ghz", "Ram", "Hdd", "ReleaseDate", "Dealer" };

        // true, пока мы сами меняем элементы из кода (чтобы они не запускали пересчёт каждый раз)
        private bool isUpdating_KMK = false;
        public FormMain_KMK()
        {
            InitializeComponent();
            textBoxSearchFirm_KMK.TextChanged += Filters_Changed;
            comboBoxFilterFirm_KMK.SelectedIndexChanged += Filters_Changed;

            numericUpDownRamMin_KMK.ValueChanged += Filters_Changed;
            numericUpDownRamMax_KMK.ValueChanged += Filters_Changed;

            comboBoxSortColumn_KMK.SelectedIndexChanged += Filters_Changed;

            radioButtonSortAsc_KMK.CheckedChanged += Filters_Changed;
            radioButtonSortDesc_KMK.CheckedChanged += Filters_Changed;

        }

        private void ShowComputers(List<Computer> list)
        {
            dataGridViewComputers_KMK.AutoGenerateColumns = false;
            dataGridViewComputers_KMK.DataSource = null;
            dataGridViewComputers_KMK.DataSource = list;
            DrawChart(list);
        }
        private void LoadComputersFormFile(string path)
        {
            try
            {
                allComputers_KMK = dataService_KMK.LoadComputers(path);
                computersPath_KMK = path;
                UpdateFirmFilterCombo();
                RefreshView();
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
            PrepareChart();
            isUpdating_KMK = true;

            comboBoxSortColumn_KMK.Items.Clear();

            comboBoxSortColumn_KMK.Items.AddRange(new object[]
            {
                "Фирма",
                "Процессор",
                "Частота",
                "ОЗУ",
                "HDD",
                "Дата выпуска",
                "Реализатор"
            });

            comboBoxSortColumn_KMK.SelectedIndex = 0;

            radioButtonSortAsc_KMK.Checked = true;

            numericUpDownRamMin_KMK.Minimum = 0;
            numericUpDownRamMin_KMK.Maximum = 1024;
            numericUpDownRamMin_KMK.Value = 0;

            numericUpDownRamMax_KMK.Minimum = 0;
            numericUpDownRamMax_KMK.Maximum = 1024;
            numericUpDownRamMax_KMK.Value = 1024;

            isUpdating_KMK = false;

            UpdateFirmFilterCombo();

            RefreshView();
        }
        private void UpdateFirmFilterCombo()
        {
            string selectedFirm =
                comboBoxFilterFirm_KMK.SelectedItem?.ToString() ?? "Все фирмы";

            isUpdating_KMK = true;

            comboBoxFilterFirm_KMK.Items.Clear();

            comboBoxFilterFirm_KMK.Items.Add("Все фирмы");

            List<string> firms = dataService_KMK.GetFirmNames(allComputers_KMK);

            foreach (string firm in firms)
            {
                comboBoxFilterFirm_KMK.Items.Add(firm);
            }

            if (comboBoxFilterFirm_KMK.Items.Contains(selectedFirm))
            {
                comboBoxFilterFirm_KMK.SelectedItem = selectedFirm;
            }
            else
            {
                comboBoxFilterFirm_KMK.SelectedIndex = 0;
            }

            isUpdating_KMK = false;
        }

        private void RefreshView()
        {
            if (isUpdating_KMK)
                return;


            List<Computer> result = new List<Computer>(allComputers_KMK);

            // Поиск по фирме
            string searchText = textBoxSearchFirm_KMK.Text.Trim();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                result = dataService_KMK.Search(result, searchText);
            }

            int ramMin = (int)numericUpDownRamMin_KMK.Value;
            int ramMax = (int)numericUpDownRamMax_KMK.Value;

            if (ramMin > ramMax)
            {
                MessageBox.Show("Минимальное значение ОЗУ не может быть больше максимального.");
                return;
            }

            // Фильтрация
            string selectedFirm = comboBoxFilterFirm_KMK.Text;

            if (selectedFirm == "Все фирмы")
            {
                List<Computer> filtered = new List<Computer>();

                foreach (string firm in dataService_KMK.GetFirmNames(result))
                {
                    filtered.AddRange(
                        dataService_KMK.Filter(result, firm, ramMin, ramMax)
                    );
                }

                result = filtered;
            }
            else if (!string.IsNullOrWhiteSpace(selectedFirm))
            {
                result = dataService_KMK.Filter(
                    result,
                    selectedFirm,
                    ramMin,
                    ramMax
                );
            }

            // Сортировка
            if (comboBoxSortColumn_KMK.SelectedIndex >= 0)
            {
                string column = sortColumns_KMK[comboBoxSortColumn_KMK.SelectedIndex];

                bool ascending = radioButtonSortAsc_KMK.Checked;

                result = dataService_KMK.Sort(result, column, ascending);
            }

            ShowComputers(result);

            toolStripStatusLabelInfo_KMK.Text =
                "Найдено компьютеров: " + result.Count;
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            RefreshView();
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
                    UpdateFirmFilterCombo();
                    RefreshView();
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
                    UpdateFirmFilterCombo();
                    RefreshView();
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
                UpdateFirmFilterCombo();
                RefreshView();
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

        private void toolStripStatusLabelInfo_KMK_Click(object sender, EventArgs e)
        {

        }

        private void buttonResetFilter_KMK_Click(object sender, EventArgs e)
        {
            isUpdating_KMK = true;

            textBoxSearchFirm_KMK.Clear();

            comboBoxFilterFirm_KMK.SelectedIndex = 0;

            numericUpDownRamMin_KMK.Value = 0;
            numericUpDownRamMax_KMK.Value = 1024;

            comboBoxSortColumn_KMK.SelectedIndex = 0;

            radioButtonSortAsc_KMK.Checked = true;

            isUpdating_KMK = false;

            RefreshView();

            toolStripStatusLabelInfo_KMK.Text = "Фильтры сброшены";
        }
        private void PrepareChart()
        {
            chartRamStats_KMK.Series.Clear();
            chartRamStats_KMK.Titles.Clear();
            chartRamStats_KMK.Legends.Clear();

            chartRamStats_KMK.Titles.Add("Количество компьютеров по объёму ОЗУ");

            var series = new Series("RamCount");
            series.ChartType = SeriesChartType.Bar;
            series.IsValueShownAsLabel = true;
            chartRamStats_KMK.Series.Add(series);

            ChartArea area = chartRamStats_KMK.ChartAreas[0];
            area.AxisX.Title = "Объём ОЗУ";
            area.AxisY.Title = "Компьютеров, шт.";
            area.AxisY.Interval = 1;
        }
        private void DrawChart(List<Computer> view)
        {
            Series series = chartRamStats_KMK.Series[0];
            series.Points.Clear();

            int position = 1;
            foreach (KeyValuePair<int, int> pair in dataService_KMK.GetRamHistogram(view))
            {
                int index = series.Points.AddXY(position, pair.Value);
                series.Points[index].AxisLabel = pair.Key + " ГБ";
                position++;
            }
        }

        private void statusStripMain_KMK_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void panelChart_KMK_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chartRamStats_KMK_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButtonShowHelp_KMK_Click(object sender, EventArgs e)
        {
            var form = new FormHelp_KMK();
            form.ShowDialog();


        }

        private void toolStripButtonInfoAutor_KMK_Click(object sender, EventArgs e)
        {
            var form = new FormAbout_KMK();
            form.ShowDialog();
        }
    }
}

