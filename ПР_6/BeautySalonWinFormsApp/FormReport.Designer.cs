namespace BeautySalonWinFormsApp
{
    partial class FormReport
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
            labelSelectMaster = new Label();
            comboBoxMaster = new ComboBox();
            buttonCreateReport = new Button();
            SuspendLayout();
            // 
            // labelSelectMaster
            // 
            labelSelectMaster.AutoSize = true;
            labelSelectMaster.Location = new Point(25, 25);
            labelSelectMaster.Name = "labelSelectMaster";
            labelSelectMaster.Size = new Size(112, 15);
            labelSelectMaster.TabIndex = 0;
            labelSelectMaster.Text = "Выберите мастера:";
            // 
            // comboBoxMaster
            // 
            comboBoxMaster.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMaster.FormattingEnabled = true;
            comboBoxMaster.Location = new Point(25, 55);
            comboBoxMaster.Name = "comboBoxMaster";
            comboBoxMaster.Size = new Size(290, 23);
            comboBoxMaster.TabIndex = 1;
            // 
            // buttonCreateReport
            // 
            buttonCreateReport.Location = new Point(98, 107);
            buttonCreateReport.Name = "buttonCreateReport";
            buttonCreateReport.Size = new Size(150, 24);
            buttonCreateReport.TabIndex = 2;
            buttonCreateReport.Text = "Сформировать отчёт";
            buttonCreateReport.UseVisualStyleBackColor = true;
            buttonCreateReport.Click += buttonCreateReport_Click;
            // 
            // FormReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 143);
            Controls.Add(buttonCreateReport);
            Controls.Add(comboBoxMaster);
            Controls.Add(labelSelectMaster);
            Name = "FormReport";
            Text = "Отчёт по записям мастера";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSelectMaster;
        private ComboBox comboBoxMaster;
        private Button buttonCreateReport;
    }
}