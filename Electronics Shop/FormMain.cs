using Electronics_Shop.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.ComponentModel;
namespace Electronics_Shop
{
    public partial class FormMain : Form
    {
        private readonly ElectronicShopContext _context;

        public FormMain()
        {
            InitializeComponent();
            _context = new ElectronicShopContext();
            dataGridViewMain.AllowUserToAddRows = false;
            dataGridViewMain.ReadOnly = false;
            dataGridViewMain.AutoGenerateColumns = true;
            dataGridViewMain.DataSource = mainBindingSource;

            comboBoxTables_why_BD.SelectedIndex = 0;
            LoadData();



        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Status_order_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker_date_sold_sold_products_ValueChanged(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            switch (comboBoxTables_why_BD.SelectedIndex)
            {
                case 0:
                    mainBindingSource.DataSource = _context.CustomersTable.ToList();
                    break;
                case 1:
                    mainBindingSource.DataSource = _context.CouriersTable.ToList();
                    break;
                case 2:
                    mainBindingSource.DataSource = _context.OrdersTable.ToList();
                    break;
                case 3:
                    mainBindingSource.DataSource = _context.ProductsTable.ToList();
                    break;
                case 4:
                    mainBindingSource.DataSource = _context.Sold_ProductsTable.ToList();
                    break;
            }

            if (dataGridViewMain.Columns["id"] != null)
                dataGridViewMain.Columns["id"].ReadOnly = true;
            if (dataGridViewMain.Columns["courier_id"] != null)
                dataGridViewMain.Columns["courier_id"].ReadOnly = true;
            switch (comboBoxTables_why_BD.Text)
            {
                case "Товары":
                    var defaultCategories = new[] { "Видеокарты", "Процессоры" };
                    var categories = defaultCategories
                        .Union(_context.ProductsTable.Select(p => p.category).Where(c => !string.IsNullOrWhiteSpace(c)))
                        .ToList();
                    ReplaceColumnWithComboBox("category", "Категория", categories, null, null);
                    break;


                case "Заказы":
                    ReplaceColumnWithComboBox("customer_id", "Покупатель", _context.CustomersTable.ToList(), "last_name", "id");
                    ReplaceColumnWithComboBox("courier_id", "Курьер", _context.CouriersTable.ToList(), "last_name", "courier_id");

                    var statuses = new[] { "Создан", "Подтвержден", "На доставке", "Выполнен" };
                    ReplaceColumnWithComboBox("status", "Статус", statuses, null, null);
                    break;

                case "Проданные товары":
                    ReplaceColumnWithComboBox("order_id", "Заказ", _context.OrdersTable.ToList(), "id", "id");
                    ReplaceColumnWithComboBox("product_id", "Товар", _context.ProductsTable.ToList(), "name", "id");
                    break;
            }
            string[] columnsToRemove = { "Customer", "Courier", "Order", "Product", "Orders", "SoldProducts" };
            foreach (var colName in columnsToRemove)
            {
                if (dataGridViewMain.Columns[colName] != null)
                    dataGridViewMain.Columns.Remove(colName);
            }

            button_analytics.Visible = (comboBoxTables_why_BD.Text == "Проданные товары");



        }

        private void comboBoxTables_why_BD_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }






        private void x_Click(object sender, EventArgs e)
        {
            var searchForm = new FormSearch(comboBoxTables_why_BD.Text, _context);

            if (searchForm.ShowDialog() == DialogResult.OK)
            {
                comboBoxTables_why_BD.SelectedItem = searchForm.SelectedTable;
                mainBindingSource.DataSource = searchForm.SearchResult;
                MessageBox.Show("Поиск выполнен успешно!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }




        private void файлToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout aboutForm = new FormAbout();
            aboutForm.Show();
        }

        private void richTextBox_specifications_products_TextChanged(object sender, EventArgs e)
        {

        }





        private void DeleteInputs()
        {
            if (dataGridViewMain.CurrentRow != null)
            {
                dataGridViewMain.Rows.Remove(dataGridViewMain.CurrentRow);
            }
        }



        private void date_sold_sold_products_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_courier_orders_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_customers_orders_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_id_order_sold_products_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            if (mainBindingSource.Current == null)
            {
                MessageBox.Show("Выберите запись для удаления!", "Виманание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Вы уверен, что хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _context.Remove(mainBindingSource.Current);
                _context.SaveChanges();
                LoadData();
                MessageBox.Show("Запись успешно удалена!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при удалении:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void box_text_find_TextChanged(object sender, EventArgs e)
        {

        }



        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            comboBoxTables_why_BD.SelectedIndex = 0;
            LoadData();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context.Dispose();
        }

        private void add_form_button_Click_1(object sender, EventArgs e)
        {
            var addForm = new FormAdd(comboBoxTables_why_BD.Text, _context);

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
                MessageBox.Show("Запись успешно добавлена!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void dataGridViewMain_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                mainBindingSource.EndEdit();
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении изменений" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadData();
            }

        }
        private void ReplaceColumnWithComboBox(string columnName, string headerText, object dataSource, string displayMember, string valueMember)
        {
            var oldCol = dataGridViewMain.Columns[columnName];
            if (oldCol == null) return;

            int index = oldCol.Index;

            var comboCol = new DataGridViewComboBoxColumn
            {
                Name = columnName,
                DataPropertyName = columnName,
                HeaderText = headerText,
                DataSource = dataSource,
                DisplayMember = displayMember,
                ValueMember = valueMember,
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                FlatStyle = FlatStyle.Flat
            };

            dataGridViewMain.Columns.RemoveAt(index);
            dataGridViewMain.Columns.Insert(index, comboCol);
        }

        private void dataGridViewMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;

        }

        private void button_analytics_Click(object sender, EventArgs e)
        {
            var analyticsForm = new AnalyticsForm(_context);
            analyticsForm.ShowDialog();
        }

        private void button_report_Click(object sender, EventArgs e)
        {
            var reportForm = new FormReport(_context);
            reportForm.ShowDialog();
        }
    }
}
