namespace Tyuiu.KorovinMK.Sprint7.Project.V12
{
    partial class FormHelp_KMK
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHelp_KMK));
            buttonCloseHelp_KMK = new Button();
            textBoxGuide_KMK = new TextBox();
            SuspendLayout();
            // 
            // buttonCloseHelp_KMK
            // 
            buttonCloseHelp_KMK.DialogResult = DialogResult.Cancel;
            buttonCloseHelp_KMK.Location = new Point(477, 457);
            buttonCloseHelp_KMK.Name = "buttonCloseHelp_KMK";
            buttonCloseHelp_KMK.Size = new Size(75, 23);
            buttonCloseHelp_KMK.TabIndex = 0;
            buttonCloseHelp_KMK.Text = "Закрыть";
            buttonCloseHelp_KMK.UseVisualStyleBackColor = true;
            buttonCloseHelp_KMK.Click += buttonCloseHelp_KMK_Click;
            // 
            // textBoxGuide_KMK
            // 
            textBoxGuide_KMK.Dock = DockStyle.Top;
            textBoxGuide_KMK.Location = new Point(0, 0);
            textBoxGuide_KMK.Multiline = true;
            textBoxGuide_KMK.Name = "textBoxGuide_KMK";
            textBoxGuide_KMK.ReadOnly = true;
            textBoxGuide_KMK.Size = new Size(584, 451);
            textBoxGuide_KMK.TabIndex = 1;
            textBoxGuide_KMK.Text = resources.GetString("textBoxGuide_KMK.Text");
            textBoxGuide_KMK.TextChanged += textBoxGuide_KMK_TextChanged;
            // 
            // FormHelp_KMK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 486);
            Controls.Add(textBoxGuide_KMK);
            Controls.Add(buttonCloseHelp_KMK);
            MinimizeBox = false;
            Name = "FormHelp_KMK";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCloseHelp_KMK;
        private TextBox textBoxGuide_KMK;
    }
}