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
            dataGridViewComputers_KMK = new DataGridView();
            ColumnFirm_KMK = new DataGridViewTextBoxColumn();
            ColumnCpu_KMK = new DataGridViewTextBoxColumn();
            ColumnGhz_KMK = new DataGridViewTextBoxColumn();
            ColumnRam_KMK = new DataGridViewTextBoxColumn();
            ColumnHdd_KMK = new DataGridViewTextBoxColumn();
            ColumnReleaseDate_KMK = new DataGridViewTextBoxColumn();
            toolStripMain_KMK = new ToolStrip();
            toolStripButtonOpenFile_KMK = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonAddComputer_KMK = new ToolStripButton();
            toolStripButtonEditComputer_KMK = new ToolStripButton();
            toolStripButtonDeleteComputer_KMK = new ToolStripButton();
            toolStripButtonSaveFile_KMK = new ToolStripButton();
            toolStripButtonSaveFileAs_KMK = new ToolStripButton();
            statusStripMain_KMK = new StatusStrip();
            toolStripStatusLabelInfo_KMK = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_KMK).BeginInit();
            toolStripMain_KMK.SuspendLayout();
            statusStripMain_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewComputers_KMK
            // 
            dataGridViewComputers_KMK.AllowUserToAddRows = false;
            dataGridViewComputers_KMK.AllowUserToDeleteRows = false;
            dataGridViewComputers_KMK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewComputers_KMK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewComputers_KMK.Columns.AddRange(new DataGridViewColumn[] { ColumnFirm_KMK, ColumnCpu_KMK, ColumnGhz_KMK, ColumnRam_KMK, ColumnHdd_KMK, ColumnReleaseDate_KMK });
            dataGridViewComputers_KMK.Dock = DockStyle.Fill;
            dataGridViewComputers_KMK.Location = new Point(0, 25);
            dataGridViewComputers_KMK.MultiSelect = false;
            dataGridViewComputers_KMK.Name = "dataGridViewComputers_KMK";
            dataGridViewComputers_KMK.ReadOnly = true;
            dataGridViewComputers_KMK.RowHeadersVisible = false;
            dataGridViewComputers_KMK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_KMK.Size = new Size(800, 403);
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
            // toolStripMain_KMK
            // 
            toolStripMain_KMK.Items.AddRange(new ToolStripItem[] { toolStripButtonOpenFile_KMK, toolStripSeparator1, toolStripButtonAddComputer_KMK, toolStripButtonEditComputer_KMK, toolStripButtonDeleteComputer_KMK, toolStripButtonSaveFile_KMK, toolStripButtonSaveFileAs_KMK });
            toolStripMain_KMK.Location = new Point(0, 0);
            toolStripMain_KMK.Name = "toolStripMain_KMK";
            toolStripMain_KMK.Size = new Size(800, 25);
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
            toolStripButtonSaveFile_KMK.Click += this.toolStripButtonSaveFile_KMK_Click;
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
            // statusStripMain_KMK
            // 
            statusStripMain_KMK.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelInfo_KMK });
            statusStripMain_KMK.Location = new Point(0, 428);
            statusStripMain_KMK.Name = "statusStripMain_KMK";
            statusStripMain_KMK.Size = new Size(800, 22);
            statusStripMain_KMK.TabIndex = 2;
            statusStripMain_KMK.Text = "statusStrip1";
            // 
            // toolStripStatusLabelInfo_KMK
            // 
            toolStripStatusLabelInfo_KMK.Name = "toolStripStatusLabelInfo_KMK";
            toolStripStatusLabelInfo_KMK.Size = new Size(118, 17);
            toolStripStatusLabelInfo_KMK.Text = "toolStripStatusLabel1";
            // 
            // FormMain_KMK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewComputers_KMK);
            Controls.Add(statusStripMain_KMK);
            Controls.Add(toolStripMain_KMK);
            Name = "FormMain_KMK";
            Text = "Form1";
            Load += FormMain_KMK_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_KMK).EndInit();
            toolStripMain_KMK.ResumeLayout(false);
            toolStripMain_KMK.PerformLayout();
            statusStripMain_KMK.ResumeLayout(false);
            statusStripMain_KMK.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewComputers_KMK;
        private DataGridViewTextBoxColumn ColumnFirm_KMK;
        private DataGridViewTextBoxColumn ColumnCpu_KMK;
        private DataGridViewTextBoxColumn ColumnGhz_KMK;
        private DataGridViewTextBoxColumn ColumnRam_KMK;
        private DataGridViewTextBoxColumn ColumnHdd_KMK;
        private DataGridViewTextBoxColumn ColumnReleaseDate_KMK;
        private ToolStrip toolStripMain_KMK;
        private ToolStripButton toolStripButtonOpenFile_KMK;
        private ToolStripButton toolStripButtonAddComputer_KMK;
        private ToolStripButton toolStripButtonEditComputer_KMK;
        private ToolStripButton toolStripButtonDeleteComputer_KMK;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButtonSaveFile_KMK;
        private ToolStripButton toolStripButtonSaveFileAs_KMK;
        private StatusStrip statusStripMain_KMK;
        private ToolStripStatusLabel toolStripStatusLabelInfo_KMK;
    }
}
