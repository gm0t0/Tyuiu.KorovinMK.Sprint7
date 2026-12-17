namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    partial class FormMain_KMK
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_KMK));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dataGridViewComputers_KMK = new DataGridView();
            ColumnFirm_KMK = new DataGridViewTextBoxColumn();
            ColumnCpu_KMK = new DataGridViewTextBoxColumn();
            ColumnGhz_KMK = new DataGridViewTextBoxColumn();
            ColumnRam_KMK = new DataGridViewTextBoxColumn();
            ColumnHdd_KMK = new DataGridViewTextBoxColumn();
            ColumnReleaseDate_KMK = new DataGridViewTextBoxColumn();
            columnDealer_KMK = new DataGridViewTextBoxColumn();
            toolStripMain_KMK = new ToolStrip();
            toolStripButtonOpenFile_KMK = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonAddComputer_KMK = new ToolStripButton();
            toolStripButtonEditComputer_KMK = new ToolStripButton();
            toolStripButtonDeleteComputer_KMK = new ToolStripButton();
            toolStripButtonSaveFile_KMK = new ToolStripButton();
            toolStripButtonSaveFileAs_KMK = new ToolStripButton();
            toolStripButtonShowHelp_KMK = new ToolStripButton();
            toolStripButtonInfoAutor_KMK = new ToolStripButton();
            panelSidebar_KMK = new Panel();
            groupBoxSearch_KMK = new GroupBox();
            groupBoxSort_KMK = new GroupBox();
            radioButtonSortDesc_KMK = new RadioButton();
            radioButtonSortAsc_KMK = new RadioButton();
            comboBoxSortColumn_KMK = new ComboBox();
            labelSortColumn_KMK = new Label();
            buttonResetFilter_KMK = new Button();
            numericUpDownRamMax_KMK = new NumericUpDown();
            numericUpDownRamMin_KMK = new NumericUpDown();
            labelRamRange_KMK = new Label();
            comboBoxFilterFirm_KMK = new ComboBox();
            labelFilterFirm_KMK = new Label();
            textBoxSearchFirm_KMK = new TextBox();
            labelSearchFirm_KMK = new Label();
            statusStripMain_KMK = new StatusStrip();
            toolStripStatusLabelInfo_KMK = new ToolStripStatusLabel();
            toolStripStatusLabelCount_KMK = new ToolStripStatusLabel();
            chartRamStats_KMK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelChart_KMK = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_KMK).BeginInit();
            toolStripMain_KMK.SuspendLayout();
            panelSidebar_KMK.SuspendLayout();
            groupBoxSearch_KMK.SuspendLayout();
            groupBoxSort_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRamMax_KMK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRamMin_KMK).BeginInit();
            statusStripMain_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartRamStats_KMK).BeginInit();
            panelChart_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewComputers_KMK
            // 
            dataGridViewComputers_KMK.AllowUserToAddRows = false;
            dataGridViewComputers_KMK.AllowUserToDeleteRows = false;
            dataGridViewComputers_KMK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewComputers_KMK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewComputers_KMK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewComputers_KMK.Columns.AddRange(new DataGridViewColumn[] { ColumnFirm_KMK, ColumnCpu_KMK, ColumnGhz_KMK, ColumnRam_KMK, ColumnHdd_KMK, ColumnReleaseDate_KMK, columnDealer_KMK });
            dataGridViewComputers_KMK.Location = new Point(0, 25);
            dataGridViewComputers_KMK.MultiSelect = false;
            dataGridViewComputers_KMK.Name = "dataGridViewComputers_KMK";
            dataGridViewComputers_KMK.ReadOnly = true;
            dataGridViewComputers_KMK.RowHeadersVisible = false;
            dataGridViewComputers_KMK.ScrollBars = ScrollBars.Vertical;
            dataGridViewComputers_KMK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_KMK.Size = new Size(659, 245);
            dataGridViewComputers_KMK.TabIndex = 0;
            dataGridViewComputers_KMK.CellContentClick += dataGridViewComputers_KMK_CellContentClick;
            // 
            // ColumnFirm_KMK
            // 
            ColumnFirm_KMK.DataPropertyName = "Firm";
            ColumnFirm_KMK.HeaderText = "Фирма";
            ColumnFirm_KMK.Name = "ColumnFirm_KMK";
            ColumnFirm_KMK.ReadOnly = true;
            // 
            // ColumnCpu_KMK
            // 
            ColumnCpu_KMK.DataPropertyName = "Cpu";
            ColumnCpu_KMK.HeaderText = "Процессор";
            ColumnCpu_KMK.Name = "ColumnCpu_KMK";
            ColumnCpu_KMK.ReadOnly = true;
            // 
            // ColumnGhz_KMK
            // 
            ColumnGhz_KMK.DataPropertyName = "Ghz";
            ColumnGhz_KMK.HeaderText = "ГГц";
            ColumnGhz_KMK.Name = "ColumnGhz_KMK";
            ColumnGhz_KMK.ReadOnly = true;
            // 
            // ColumnRam_KMK
            // 
            ColumnRam_KMK.DataPropertyName = "Ram";
            ColumnRam_KMK.HeaderText = "ОЗУ, ГБ";
            ColumnRam_KMK.Name = "ColumnRam_KMK";
            ColumnRam_KMK.ReadOnly = true;
            // 
            // ColumnHdd_KMK
            // 
            ColumnHdd_KMK.DataPropertyName = "Hdd";
            ColumnHdd_KMK.HeaderText = "HDD, ГБ";
            ColumnHdd_KMK.Name = "ColumnHdd_KMK";
            ColumnHdd_KMK.ReadOnly = true;
            // 
            // ColumnReleaseDate_KMK
            // 
            ColumnReleaseDate_KMK.DataPropertyName = "ReleaseDate";
            dataGridViewCellStyle1.Format = "yyyy-MM-dd";
            ColumnReleaseDate_KMK.DefaultCellStyle = dataGridViewCellStyle1;
            ColumnReleaseDate_KMK.HeaderText = "Дата";
            ColumnReleaseDate_KMK.Name = "ColumnReleaseDate_KMK";
            ColumnReleaseDate_KMK.ReadOnly = true;
            // 
            // columnDealer_KMK
            // 
            columnDealer_KMK.DataPropertyName = "Dealer";
            columnDealer_KMK.HeaderText = "Реализатор";
            columnDealer_KMK.Name = "columnDealer_KMK";
            columnDealer_KMK.ReadOnly = true;
            // 
            // toolStripMain_KMK
            // 
            toolStripMain_KMK.Items.AddRange(new ToolStripItem[] { toolStripButtonOpenFile_KMK, toolStripSeparator1, toolStripButtonAddComputer_KMK, toolStripButtonEditComputer_KMK, toolStripButtonDeleteComputer_KMK, toolStripButtonSaveFile_KMK, toolStripButtonSaveFileAs_KMK, toolStripButtonShowHelp_KMK, toolStripButtonInfoAutor_KMK });
            toolStripMain_KMK.Location = new Point(0, 0);
            toolStripMain_KMK.Name = "toolStripMain_KMK";
            toolStripMain_KMK.Size = new Size(962, 25);
            toolStripMain_KMK.TabIndex = 1;
            toolStripMain_KMK.Text = "toolStrip1";
            toolStripMain_KMK.ItemClicked += toolStripMain_KMK_ItemClicked;
            // 
            // toolStripButtonOpenFile_KMK
            // 
            toolStripButtonOpenFile_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpenFile_KMK.Image = (Image)resources.GetObject("toolStripButtonOpenFile_KMK.Image");
            toolStripButtonOpenFile_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonOpenFile_KMK.Name = "toolStripButtonOpenFile_KMK";
            toolStripButtonOpenFile_KMK.Size = new Size(58, 22);
            toolStripButtonOpenFile_KMK.Text = "Открыть";
            toolStripButtonOpenFile_KMK.ToolTipText = "Открыть файл данных в CSV";
            toolStripButtonOpenFile_KMK.Click += toolStripButtonOpenFile_KMK_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // toolStripButtonAddComputer_KMK
            // 
            toolStripButtonAddComputer_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAddComputer_KMK.Image = (Image)resources.GetObject("toolStripButtonAddComputer_KMK.Image");
            toolStripButtonAddComputer_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddComputer_KMK.Name = "toolStripButtonAddComputer_KMK";
            toolStripButtonAddComputer_KMK.Size = new Size(63, 22);
            toolStripButtonAddComputer_KMK.Text = "Добавить";
            toolStripButtonAddComputer_KMK.ToolTipText = "Добавить новый компьютер";
            toolStripButtonAddComputer_KMK.Click += toolStripButtonAddComputer_KMK_Click;
            // 
            // toolStripButtonEditComputer_KMK
            // 
            toolStripButtonEditComputer_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEditComputer_KMK.Image = (Image)resources.GetObject("toolStripButtonEditComputer_KMK.Image");
            toolStripButtonEditComputer_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonEditComputer_KMK.Name = "toolStripButtonEditComputer_KMK";
            toolStripButtonEditComputer_KMK.Size = new Size(65, 22);
            toolStripButtonEditComputer_KMK.Text = "Изменить";
            toolStripButtonEditComputer_KMK.ToolTipText = "Изменить выбранную запись";
            toolStripButtonEditComputer_KMK.Click += toolStripButtonEditComputer_KMK_Click;
            // 
            // toolStripButtonDeleteComputer_KMK
            // 
            toolStripButtonDeleteComputer_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDeleteComputer_KMK.Image = (Image)resources.GetObject("toolStripButtonDeleteComputer_KMK.Image");
            toolStripButtonDeleteComputer_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonDeleteComputer_KMK.Name = "toolStripButtonDeleteComputer_KMK";
            toolStripButtonDeleteComputer_KMK.Size = new Size(55, 22);
            toolStripButtonDeleteComputer_KMK.Text = "Удалить";
            toolStripButtonDeleteComputer_KMK.ToolTipText = "Удалить выбранную запись";
            toolStripButtonDeleteComputer_KMK.Click += toolStripButtonDeleteComputer_KMK_Click;
            // 
            // toolStripButtonSaveFile_KMK
            // 
            toolStripButtonSaveFile_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSaveFile_KMK.Image = (Image)resources.GetObject("toolStripButtonSaveFile_KMK.Image");
            toolStripButtonSaveFile_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonSaveFile_KMK.Name = "toolStripButtonSaveFile_KMK";
            toolStripButtonSaveFile_KMK.Size = new Size(69, 22);
            toolStripButtonSaveFile_KMK.Text = "Сохранить";
            toolStripButtonSaveFile_KMK.ToolTipText = "Сохранить данные в текущий файл CSV";
            toolStripButtonSaveFile_KMK.Click += toolStripButtonSaveFile_KMK_Click;
            // 
            // toolStripButtonSaveFileAs_KMK
            // 
            toolStripButtonSaveFileAs_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSaveFileAs_KMK.Image = (Image)resources.GetObject("toolStripButtonSaveFileAs_KMK.Image");
            toolStripButtonSaveFileAs_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonSaveFileAs_KMK.Name = "toolStripButtonSaveFileAs_KMK";
            toolStripButtonSaveFileAs_KMK.Size = new Size(99, 22);
            toolStripButtonSaveFileAs_KMK.Text = "Сохранить как...";
            toolStripButtonSaveFileAs_KMK.ToolTipText = "Сохранить данные в новый файл CSV";
            toolStripButtonSaveFileAs_KMK.Click += toolStripButtonSaveFileAs_KMK_Click;
            // 
            // toolStripButtonShowHelp_KMK
            // 
            toolStripButtonShowHelp_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonShowHelp_KMK.Image = (Image)resources.GetObject("toolStripButtonShowHelp_KMK.Image");
            toolStripButtonShowHelp_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonShowHelp_KMK.Margin = new Padding(370, 1, 0, 2);
            toolStripButtonShowHelp_KMK.Name = "toolStripButtonShowHelp_KMK";
            toolStripButtonShowHelp_KMK.Size = new Size(80, 22);
            toolStripButtonShowHelp_KMK.Text = "Руководство";
            toolStripButtonShowHelp_KMK.ToolTipText = "Открыть краткое руководство пользования программой";
            toolStripButtonShowHelp_KMK.Click += toolStripButtonShowHelp_KMK_Click;
            // 
            // toolStripButtonInfoAutor_KMK
            // 
            toolStripButtonInfoAutor_KMK.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonInfoAutor_KMK.Image = (Image)resources.GetObject("toolStripButtonInfoAutor_KMK.Image");
            toolStripButtonInfoAutor_KMK.ImageTransparentColor = Color.Magenta;
            toolStripButtonInfoAutor_KMK.Name = "toolStripButtonInfoAutor_KMK";
            toolStripButtonInfoAutor_KMK.Size = new Size(86, 19);
            toolStripButtonInfoAutor_KMK.Text = "О программе";
            toolStripButtonInfoAutor_KMK.ToolTipText = "Сведения о программе и авторе";
            toolStripButtonInfoAutor_KMK.Click += toolStripButtonInfoAutor_KMK_Click;
            // 
            // panelSidebar_KMK
            // 
            panelSidebar_KMK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelSidebar_KMK.Controls.Add(groupBoxSearch_KMK);
            panelSidebar_KMK.Location = new Point(665, 25);
            panelSidebar_KMK.Name = "panelSidebar_KMK";
            panelSidebar_KMK.Size = new Size(297, 245);
            panelSidebar_KMK.TabIndex = 3;
            // 
            // groupBoxSearch_KMK
            // 
            groupBoxSearch_KMK.Controls.Add(groupBoxSort_KMK);
            groupBoxSearch_KMK.Controls.Add(buttonResetFilter_KMK);
            groupBoxSearch_KMK.Controls.Add(numericUpDownRamMax_KMK);
            groupBoxSearch_KMK.Controls.Add(numericUpDownRamMin_KMK);
            groupBoxSearch_KMK.Controls.Add(labelRamRange_KMK);
            groupBoxSearch_KMK.Controls.Add(comboBoxFilterFirm_KMK);
            groupBoxSearch_KMK.Controls.Add(labelFilterFirm_KMK);
            groupBoxSearch_KMK.Controls.Add(textBoxSearchFirm_KMK);
            groupBoxSearch_KMK.Controls.Add(labelSearchFirm_KMK);
            groupBoxSearch_KMK.Location = new Point(3, 0);
            groupBoxSearch_KMK.Name = "groupBoxSearch_KMK";
            groupBoxSearch_KMK.Size = new Size(291, 229);
            groupBoxSearch_KMK.TabIndex = 0;
            groupBoxSearch_KMK.TabStop = false;
            groupBoxSearch_KMK.Text = "Поиск и фильтр";
            // 
            // groupBoxSort_KMK
            // 
            groupBoxSort_KMK.Controls.Add(radioButtonSortDesc_KMK);
            groupBoxSort_KMK.Controls.Add(radioButtonSortAsc_KMK);
            groupBoxSort_KMK.Controls.Add(comboBoxSortColumn_KMK);
            groupBoxSort_KMK.Controls.Add(labelSortColumn_KMK);
            groupBoxSort_KMK.Location = new Point(143, 22);
            groupBoxSort_KMK.Name = "groupBoxSort_KMK";
            groupBoxSort_KMK.Size = new Size(139, 136);
            groupBoxSort_KMK.TabIndex = 1;
            groupBoxSort_KMK.TabStop = false;
            groupBoxSort_KMK.Text = "Сортировка";
            // 
            // radioButtonSortDesc_KMK
            // 
            radioButtonSortDesc_KMK.AutoSize = true;
            radioButtonSortDesc_KMK.Location = new Point(11, 92);
            radioButtonSortDesc_KMK.Name = "radioButtonSortDesc_KMK";
            radioButtonSortDesc_KMK.Size = new Size(102, 19);
            radioButtonSortDesc_KMK.TabIndex = 3;
            radioButtonSortDesc_KMK.TabStop = true;
            radioButtonSortDesc_KMK.Text = "По убыванию";
            radioButtonSortDesc_KMK.UseVisualStyleBackColor = true;
            // 
            // radioButtonSortAsc_KMK
            // 
            radioButtonSortAsc_KMK.AutoSize = true;
            radioButtonSortAsc_KMK.Checked = true;
            radioButtonSortAsc_KMK.Location = new Point(11, 67);
            radioButtonSortAsc_KMK.Name = "radioButtonSortAsc_KMK";
            radioButtonSortAsc_KMK.Size = new Size(116, 19);
            radioButtonSortAsc_KMK.TabIndex = 2;
            radioButtonSortAsc_KMK.TabStop = true;
            radioButtonSortAsc_KMK.Text = "По возрастанию";
            radioButtonSortAsc_KMK.UseVisualStyleBackColor = true;
            // 
            // comboBoxSortColumn_KMK
            // 
            comboBoxSortColumn_KMK.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortColumn_KMK.FormattingEnabled = true;
            comboBoxSortColumn_KMK.Location = new Point(6, 38);
            comboBoxSortColumn_KMK.Name = "comboBoxSortColumn_KMK";
            comboBoxSortColumn_KMK.Size = new Size(121, 23);
            comboBoxSortColumn_KMK.TabIndex = 1;
            // 
            // labelSortColumn_KMK
            // 
            labelSortColumn_KMK.AutoSize = true;
            labelSortColumn_KMK.Location = new Point(6, 20);
            labelSortColumn_KMK.Name = "labelSortColumn_KMK";
            labelSortColumn_KMK.Size = new Size(95, 15);
            labelSortColumn_KMK.TabIndex = 0;
            labelSortColumn_KMK.Text = "Сортировать по";
            // 
            // buttonResetFilter_KMK
            // 
            buttonResetFilter_KMK.Location = new Point(207, 165);
            buttonResetFilter_KMK.Name = "buttonResetFilter_KMK";
            buttonResetFilter_KMK.Size = new Size(75, 23);
            buttonResetFilter_KMK.TabIndex = 7;
            buttonResetFilter_KMK.Text = "Сбросить";
            buttonResetFilter_KMK.UseVisualStyleBackColor = true;
            buttonResetFilter_KMK.Click += buttonResetFilter_KMK_Click;
            // 
            // numericUpDownRamMax_KMK
            // 
            numericUpDownRamMax_KMK.Location = new Point(6, 165);
            numericUpDownRamMax_KMK.Maximum = new decimal(new int[] { 1024, 0, 0, 0 });
            numericUpDownRamMax_KMK.Name = "numericUpDownRamMax_KMK";
            numericUpDownRamMax_KMK.Size = new Size(120, 23);
            numericUpDownRamMax_KMK.TabIndex = 6;
            numericUpDownRamMax_KMK.Value = new decimal(new int[] { 1024, 0, 0, 0 });
            // 
            // numericUpDownRamMin_KMK
            // 
            numericUpDownRamMin_KMK.Location = new Point(6, 136);
            numericUpDownRamMin_KMK.Maximum = new decimal(new int[] { 1024, 0, 0, 0 });
            numericUpDownRamMin_KMK.Name = "numericUpDownRamMin_KMK";
            numericUpDownRamMin_KMK.Size = new Size(120, 23);
            numericUpDownRamMin_KMK.TabIndex = 5;
            // 
            // labelRamRange_KMK
            // 
            labelRamRange_KMK.AutoSize = true;
            labelRamRange_KMK.Location = new Point(2, 118);
            labelRamRange_KMK.Name = "labelRamRange_KMK";
            labelRamRange_KMK.Size = new Size(98, 15);
            labelRamRange_KMK.TabIndex = 4;
            labelRamRange_KMK.Text = "ОЗУ, ГБ (от и до)";
            // 
            // comboBoxFilterFirm_KMK
            // 
            comboBoxFilterFirm_KMK.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxFilterFirm_KMK.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterFirm_KMK.FormattingEnabled = true;
            comboBoxFilterFirm_KMK.Location = new Point(6, 92);
            comboBoxFilterFirm_KMK.Name = "comboBoxFilterFirm_KMK";
            comboBoxFilterFirm_KMK.Size = new Size(122, 23);
            comboBoxFilterFirm_KMK.TabIndex = 3;
            // 
            // labelFilterFirm_KMK
            // 
            labelFilterFirm_KMK.AutoSize = true;
            labelFilterFirm_KMK.Location = new Point(2, 74);
            labelFilterFirm_KMK.Name = "labelFilterFirm_KMK";
            labelFilterFirm_KMK.Size = new Size(45, 15);
            labelFilterFirm_KMK.TabIndex = 2;
            labelFilterFirm_KMK.Text = "Фирма";
            // 
            // textBoxSearchFirm_KMK
            // 
            textBoxSearchFirm_KMK.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearchFirm_KMK.Location = new Point(6, 48);
            textBoxSearchFirm_KMK.Name = "textBoxSearchFirm_KMK";
            textBoxSearchFirm_KMK.Size = new Size(122, 23);
            textBoxSearchFirm_KMK.TabIndex = 1;
            // 
            // labelSearchFirm_KMK
            // 
            labelSearchFirm_KMK.AutoSize = true;
            labelSearchFirm_KMK.Location = new Point(2, 30);
            labelSearchFirm_KMK.Name = "labelSearchFirm_KMK";
            labelSearchFirm_KMK.Size = new Size(100, 15);
            labelSearchFirm_KMK.TabIndex = 0;
            labelSearchFirm_KMK.Text = "Поиск по фирме";
            // 
            // statusStripMain_KMK
            // 
            statusStripMain_KMK.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelInfo_KMK, toolStripStatusLabelCount_KMK });
            statusStripMain_KMK.Location = new Point(0, 546);
            statusStripMain_KMK.Name = "statusStripMain_KMK";
            statusStripMain_KMK.Size = new Size(962, 22);
            statusStripMain_KMK.TabIndex = 4;
            statusStripMain_KMK.Text = "statusStrip1";
            statusStripMain_KMK.ItemClicked += statusStripMain_KMK_ItemClicked;
            // 
            // toolStripStatusLabelInfo_KMK
            // 
            toolStripStatusLabelInfo_KMK.Name = "toolStripStatusLabelInfo_KMK";
            toolStripStatusLabelInfo_KMK.Size = new Size(829, 17);
            toolStripStatusLabelInfo_KMK.Spring = true;
            toolStripStatusLabelInfo_KMK.Text = "Готов к работе";
            toolStripStatusLabelInfo_KMK.TextAlign = ContentAlignment.MiddleLeft;
            toolStripStatusLabelInfo_KMK.Click += toolStripStatusLabelInfo_KMK_Click;
            // 
            // toolStripStatusLabelCount_KMK
            // 
            toolStripStatusLabelCount_KMK.Name = "toolStripStatusLabelCount_KMK";
            toolStripStatusLabelCount_KMK.Size = new Size(118, 17);
            toolStripStatusLabelCount_KMK.Text = "toolStripStatusLabel1";
            // 
            // chartRamStats_KMK
            // 
            chartArea1.AlignmentOrientation = System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations.Horizontal;
            chartArea1.Name = "ChartArea1";
            chartRamStats_KMK.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartRamStats_KMK.Legends.Add(legend1);
            chartRamStats_KMK.Location = new Point(3, 0);
            chartRamStats_KMK.Name = "chartRamStats_KMK";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartRamStats_KMK.Series.Add(series1);
            chartRamStats_KMK.Size = new Size(956, 250);
            chartRamStats_KMK.TabIndex = 5;
            chartRamStats_KMK.Text = "chart1";
            chartRamStats_KMK.Click += chartRamStats_KMK_Click;
            // 
            // panelChart_KMK
            // 
            panelChart_KMK.Controls.Add(chartRamStats_KMK);
            panelChart_KMK.Dock = DockStyle.Bottom;
            panelChart_KMK.Location = new Point(0, 286);
            panelChart_KMK.Name = "panelChart_KMK";
            panelChart_KMK.Size = new Size(962, 260);
            panelChart_KMK.TabIndex = 6;
            panelChart_KMK.Paint += panelChart_KMK_Paint;
            // 
            // FormMain_KMK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 568);
            Controls.Add(panelChart_KMK);
            Controls.Add(dataGridViewComputers_KMK);
            Controls.Add(statusStripMain_KMK);
            Controls.Add(panelSidebar_KMK);
            Controls.Add(toolStripMain_KMK);
            Name = "FormMain_KMK";
            Text = "Form1";
            Load += FormMain_KMK_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_KMK).EndInit();
            toolStripMain_KMK.ResumeLayout(false);
            toolStripMain_KMK.PerformLayout();
            panelSidebar_KMK.ResumeLayout(false);
            groupBoxSearch_KMK.ResumeLayout(false);
            groupBoxSearch_KMK.PerformLayout();
            groupBoxSort_KMK.ResumeLayout(false);
            groupBoxSort_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRamMax_KMK).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRamMin_KMK).EndInit();
            statusStripMain_KMK.ResumeLayout(false);
            statusStripMain_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartRamStats_KMK).EndInit();
            panelChart_KMK.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewComputers_KMK;
        private ToolStrip toolStripMain_KMK;
        private ToolStripButton toolStripButtonOpenFile_KMK;
        private ToolStripButton toolStripButtonAddComputer_KMK;
        private ToolStripButton toolStripButtonEditComputer_KMK;
        private ToolStripButton toolStripButtonDeleteComputer_KMK;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButtonSaveFile_KMK;
        private ToolStripButton toolStripButtonSaveFileAs_KMK;
        private DataGridViewTextBoxColumn ColumnFirm_KMK;
        private DataGridViewTextBoxColumn ColumnCpu_KMK;
        private DataGridViewTextBoxColumn ColumnGhz_KMK;
        private DataGridViewTextBoxColumn ColumnRam_KMK;
        private DataGridViewTextBoxColumn ColumnHdd_KMK;
        private DataGridViewTextBoxColumn ColumnReleaseDate_KMK;
        private DataGridViewTextBoxColumn columnDealer_KMK;
        private Panel panelSidebar_KMK;
        private GroupBox groupBoxSearch_KMK;
        private Label labelSearchFirm_KMK;
        private NumericUpDown numericUpDownRamMax_KMK;
        private NumericUpDown numericUpDownRamMin_KMK;
        private Label labelRamRange_KMK;
        private TextBox textBoxSearchFirm_KMK;
        private GroupBox groupBoxSort_KMK;
        private RadioButton radioButtonSortDesc_KMK;
        private RadioButton radioButtonSortAsc_KMK;
        private ComboBox comboBoxSortColumn_KMK;
        private Label labelSortColumn_KMK;
        private Button buttonResetFilter_KMK;
        private StatusStrip statusStripMain_KMK;
        
        private ToolStripStatusLabel toolStripStatusLabelInfo_KMK;
        private ToolStripStatusLabel toolStripStatusLabelCount_KMK;
        private ComboBox comboBoxFilterFirm_KMK;
        private Label labelFilterFirm_KMK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRamStats_KMK;
        private Panel panelChart_KMK;
        private ToolStripButton toolStripButtonShowHelp_KMK;
        private ToolStripButton toolStripButtonInfoAutor_KMK;
    }
}
