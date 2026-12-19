namespace Electronics_Shop
{
    partial class FormMain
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
            components = new System.ComponentModel.Container();
            WHY_BD = new Label();
            comboBoxTables_why_BD = new ComboBox();
            dataGridViewMain = new DataGridView();
            mainBindingSource = new BindingSource(components);
            delete_button = new Button();
            button_find = new Button();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            add_form_button = new Button();
            button_analytics = new Button();
            button_report = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mainBindingSource).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // WHY_BD
            // 
            WHY_BD.AutoSize = true;
            WHY_BD.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            WHY_BD.Location = new Point(10, 17);
            WHY_BD.Name = "WHY_BD";
            WHY_BD.Size = new Size(151, 20);
            WHY_BD.TabIndex = 2;
            WHY_BD.Text = "Выбор базы данных";
            // 
            // comboBoxTables_why_BD
            // 
            comboBoxTables_why_BD.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTables_why_BD.FormattingEnabled = true;
            comboBoxTables_why_BD.Items.AddRange(new object[] { "Покупатели", "Курьеры", "Заказы", "Товары", "Проданные товары" });
            comboBoxTables_why_BD.Location = new Point(167, 14);
            comboBoxTables_why_BD.Margin = new Padding(3, 2, 3, 2);
            comboBoxTables_why_BD.Name = "comboBoxTables_why_BD";
            comboBoxTables_why_BD.Size = new Size(160, 23);
            comboBoxTables_why_BD.TabIndex = 3;
            comboBoxTables_why_BD.SelectedIndexChanged += comboBoxTables_why_BD_SelectedIndexChanged;
            // 
            // dataGridViewMain
            // 
            dataGridViewMain.AutoGenerateColumns = false;
            dataGridViewMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMain.DataSource = mainBindingSource;
            dataGridViewMain.Location = new Point(10, 40);
            dataGridViewMain.Margin = new Padding(3, 2, 3, 2);
            dataGridViewMain.Name = "dataGridViewMain";
            dataGridViewMain.RowHeadersWidth = 51;
            dataGridViewMain.Size = new Size(1254, 301);
            dataGridViewMain.TabIndex = 9;
            dataGridViewMain.CellContentClick += dataGridViewMain_CellContentClick;
            dataGridViewMain.CellEndEdit += dataGridViewMain_CellEndEdit;
            dataGridViewMain.DataError += dataGridViewMain_DataError;
            // 
            // delete_button
            // 
            delete_button.AccessibleRole = AccessibleRole.TitleBar;
            delete_button.Location = new Point(171, 356);
            delete_button.Margin = new Padding(3, 2, 3, 2);
            delete_button.Name = "delete_button";
            delete_button.Size = new Size(156, 22);
            delete_button.TabIndex = 10;
            delete_button.Text = "Удалить запись";
            delete_button.UseVisualStyleBackColor = true;
            delete_button.Click += delete_button_Click;
            // 
            // button_find
            // 
            button_find.Location = new Point(333, 356);
            button_find.Margin = new Padding(3, 2, 3, 2);
            button_find.Name = "button_find";
            button_find.Size = new Size(156, 22);
            button_find.TabIndex = 12;
            button_find.Text = "Найти запись";
            button_find.UseVisualStyleBackColor = true;
            button_find.Click += x_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(1276, 24);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            файлToolStripMenuItem.Click += файлToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(108, 22);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(149, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // add_form_button
            // 
            add_form_button.Location = new Point(5, 356);
            add_form_button.Name = "add_form_button";
            add_form_button.Size = new Size(160, 23);
            add_form_button.TabIndex = 14;
            add_form_button.Text = "Добавить запись";
            add_form_button.UseVisualStyleBackColor = true;
            add_form_button.Click += add_form_button_Click_1;
            // 
            // button_analytics
            // 
            button_analytics.Location = new Point(657, 356);
            button_analytics.Margin = new Padding(3, 2, 3, 2);
            button_analytics.Name = "button_analytics";
            button_analytics.Size = new Size(156, 22);
            button_analytics.TabIndex = 15;
            button_analytics.Text = "Анализ данных";
            button_analytics.UseVisualStyleBackColor = true;
            button_analytics.Visible = false;
            button_analytics.Click += button_analytics_Click;
            // 
            // button_report
            // 
            button_report.Location = new Point(495, 356);
            button_report.Name = "button_report";
            button_report.Size = new Size(156, 23);
            button_report.TabIndex = 16;
            button_report.Text = "Сформировать отчет";
            button_report.UseVisualStyleBackColor = true;
            button_report.Click += button_report_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1276, 384);
            Controls.Add(button_report);
            Controls.Add(button_analytics);
            Controls.Add(add_form_button);
            Controls.Add(button_find);
            Controls.Add(delete_button);
            Controls.Add(dataGridViewMain);
            Controls.Add(comboBoxTables_why_BD);
            Controls.Add(WHY_BD);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormMain";
            Text = "InternetShop_DB";
            FormClosing += FormMain_FormClosing;
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain).EndInit();
            ((System.ComponentModel.ISupportInitialize)mainBindingSource).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label WHY_BD;
        private ComboBox comboBoxTables_why_BD;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private DataGridView dataGridViewMain;
        private Button delete_button;
        private Button button_find;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private Button add_form_button;
        private BindingSource mainBindingSource;
        private Button button_analytics;
        private Button button_report;
    }
}
