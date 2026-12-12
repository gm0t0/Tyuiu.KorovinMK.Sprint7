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
            dataGridViewComputers_KMK = new DataGridView();
            ColumnFirm_KMK = new DataGridViewTextBoxColumn();
            ColumnCpu_KMK = new DataGridViewTextBoxColumn();
            ColumnGhz_KMK = new DataGridViewTextBoxColumn();
            ColumnRam_KMK = new DataGridViewTextBoxColumn();
            ColumnHdd_KMK = new DataGridViewTextBoxColumn();
            ColumnReleaseDate_KMK = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_KMK).BeginInit();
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
            dataGridViewComputers_KMK.Location = new Point(0, 0);
            dataGridViewComputers_KMK.MultiSelect = false;
            dataGridViewComputers_KMK.Name = "dataGridViewComputers_KMK";
            dataGridViewComputers_KMK.ReadOnly = true;
            dataGridViewComputers_KMK.RowHeadersVisible = false;
            dataGridViewComputers_KMK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_KMK.Size = new Size(800, 450);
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
            // FormMain_KMK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewComputers_KMK);
            Name = "FormMain_KMK";
            Text = "Form1";
            Load += FormMain_KMK_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_KMK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewComputers_KMK;
        private DataGridViewTextBoxColumn ColumnFirm_KMK;
        private DataGridViewTextBoxColumn ColumnCpu_KMK;
        private DataGridViewTextBoxColumn ColumnGhz_KMK;
        private DataGridViewTextBoxColumn ColumnRam_KMK;
        private DataGridViewTextBoxColumn ColumnHdd_KMK;
        private DataGridViewTextBoxColumn ColumnReleaseDate_KMK;
    }
}
