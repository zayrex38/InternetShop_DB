namespace Electronics_Shop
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
            label_report = new Label();
            comboBoxCategory_report = new ComboBox();
            button_create_report = new Button();
            SuspendLayout();
            // 
            // label_report
            // 
            label_report.AutoSize = true;
            label_report.Font = new Font("Segoe UI", 12F);
            label_report.Location = new Point(12, 20);
            label_report.Name = "label_report";
            label_report.Size = new Size(161, 21);
            label_report.TabIndex = 0;
            label_report.Text = "Выберите категорию";

            // comboBoxCategory_report
            // 
            comboBoxCategory_report.FormattingEnabled = true;
            comboBoxCategory_report.Location = new Point(179, 22);
            comboBoxCategory_report.Name = "comboBoxCategory_report";
            comboBoxCategory_report.Size = new Size(164, 23);
            comboBoxCategory_report.TabIndex = 1;
            comboBoxCategory_report.SelectedIndexChanged += comboBoxCategory_report_SelectedIndexChanged;
            // 
            // button_create_report
            // 
            button_create_report.Location = new Point(68, 80);
            button_create_report.Name = "button_create_report";
            button_create_report.Size = new Size(235, 23);
            button_create_report.TabIndex = 2;
            button_create_report.Text = "Сформировать отчет";
            button_create_report.UseVisualStyleBackColor = true;
            button_create_report.Click += this.button_create_report_Click;
            // 
            // FormReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 128);
            Controls.Add(button_create_report);
            Controls.Add(comboBoxCategory_report);
            Controls.Add(label_report);
            Name = "FormReport";
            Text = "Отчет";
            Load += this.FormReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_report;
        private ComboBox comboBoxCategory_report;
        private Button button_create_report;
    }
}