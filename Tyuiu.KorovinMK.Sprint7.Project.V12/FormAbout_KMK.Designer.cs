namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    partial class FormAbout_KMK
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelAppName_KMK = new Label();
            labelVersion_KMK = new Label();
            labelTask_KMK = new Label();
            labelAuthor_KMK = new Label();
            labelGroup_KMK = new Label();
            labelYear_KMK = new Label();
            buttonClose_KMK = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelAppName_KMK
            // 
            labelAppName_KMK.AutoSize = true;
            labelAppName_KMK.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelAppName_KMK.Location = new Point(100, 9);
            labelAppName_KMK.Name = "labelAppName_KMK";
            labelAppName_KMK.Size = new Size(207, 21);
            labelAppName_KMK.TabIndex = 0;
            labelAppName_KMK.Text = "Учёт персональных ЭВМ";
            // 
            // labelVersion_KMK
            // 
            labelVersion_KMK.AutoSize = true;
            labelVersion_KMK.Location = new Point(179, 42);
            labelVersion_KMK.Name = "labelVersion_KMK";
            labelVersion_KMK.Size = new Size(64, 15);
            labelVersion_KMK.TabIndex = 1;
            labelVersion_KMK.Text = "Версия 1.0";
            // 
            // labelTask_KMK
            // 
            labelTask_KMK.Location = new Point(179, 57);
            labelTask_KMK.Name = "labelTask_KMK";
            labelTask_KMK.Size = new Size(222, 38);
            labelTask_KMK.TabIndex = 2;
            labelTask_KMK.Text = "Спринт 7, вариант 12. \r\nПредметная область: персональные ЭВМ";
            // 
            // labelAuthor_KMK
            // 
            labelAuthor_KMK.AutoSize = true;
            labelAuthor_KMK.Location = new Point(179, 95);
            labelAuthor_KMK.Name = "labelAuthor_KMK";
            labelAuthor_KMK.Size = new Size(193, 15);
            labelAuthor_KMK.TabIndex = 3;
            labelAuthor_KMK.Text = "Коровин Матвей Константинович";
            // 
            // labelGroup_KMK
            // 
            labelGroup_KMK.AutoSize = true;
            labelGroup_KMK.Location = new Point(179, 120);
            labelGroup_KMK.Name = "labelGroup_KMK";
            labelGroup_KMK.Size = new Size(117, 15);
            labelGroup_KMK.TabIndex = 4;
            labelGroup_KMK.Text = "Группа ИСТНб-26-1";
            // 
            // labelYear_KMK
            // 
            labelYear_KMK.AutoSize = true;
            labelYear_KMK.Location = new Point(179, 145);
            labelYear_KMK.Name = "labelYear_KMK";
            labelYear_KMK.Size = new Size(128, 15);
            labelYear_KMK.TabIndex = 5;
            labelYear_KMK.Text = "Дата разработки: 2026";
            // 
            // buttonClose_KMK
            // 
            buttonClose_KMK.DialogResult = DialogResult.Cancel;
            buttonClose_KMK.Location = new Point(179, 178);
            buttonClose_KMK.Name = "buttonClose_KMK";
            buttonClose_KMK.Size = new Size(75, 23);
            buttonClose_KMK.TabIndex = 6;
            buttonClose_KMK.Text = "Закрыть";
            buttonClose_KMK.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.photo_150x200;
            pictureBox1.Location = new Point(12, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(148, 196);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // FormAbout_KMK
            // 
            AcceptButton = buttonClose_KMK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonClose_KMK;
            ClientSize = new Size(397, 246);
            Controls.Add(pictureBox1);
            Controls.Add(buttonClose_KMK);
            Controls.Add(labelYear_KMK);
            Controls.Add(labelGroup_KMK);
            Controls.Add(labelAuthor_KMK);
            Controls.Add(labelTask_KMK);
            Controls.Add(labelVersion_KMK);
            Controls.Add(labelAppName_KMK);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_KMK";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAppName_KMK;
        private Label labelVersion_KMK;
        private Label labelTask_KMK;
        private Label labelAuthor_KMK;
        private Label labelGroup_KMK;
        private Label labelYear_KMK;
        private Button buttonClose_KMK;
        private PictureBox pictureBox1;
    }
}