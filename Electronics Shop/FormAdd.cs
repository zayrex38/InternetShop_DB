using Electronics_Shop.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronics_Shop.Data
{
    public partial class FormAdd : Form
    {
        private string selectedTable;
        private readonly ElectronicShopContext _context;

        public FormAdd(string tableName, ElectronicShopContext context)
        {
            InitializeComponent();
            selectedTable = tableName;
            _context = context;

            SetupPanel();
        }

        
        

        private void SetupPanel()
        {
            panelCustomers.Visible = false;
            panel_couries.Visible = false;
            panel_orders.Visible = false;
            panel_products.Visible = false;
            panel_sold_products.Visible = false;

            switch (selectedTable)
            {
                case "Покупатели":
                    panelCustomers.Visible = true;
                    break;
                case "Курьеры":
                    panel_couries.Visible = true;
                    break;
                case "Заказы":
                    panel_orders.Visible = true;
                    comboBox_customers_orders.DataSource = _context.CustomersTable.ToList();
                    comboBox_customers_orders.DisplayMember = "last_name";
                    comboBox_customers_orders.ValueMember = "id";

                    comboBox_courier_orders.DataSource = _context.CouriersTable.ToList();
                    comboBox_courier_orders.DisplayMember = "last_name";
                    comboBox_courier_orders.ValueMember = "courier_id";
                    break;
                case "Товары":
                    panel_products.Visible = true;
                    break;
                case "Проданные товары":
                    panel_sold_products.Visible = true;
                    comboBox_sold_products.DataSource = _context.ProductsTable.ToList();
                    comboBox_sold_products.DisplayMember = "name";
                    comboBox_sold_products.ValueMember = "id";

                    comboBox_id_order_sold_products.DataSource = _context.OrdersTable.ToList();
                    comboBox_id_order_sold_products.DisplayMember = "id";
                    comboBox_id_order_sold_products.ValueMember = "id";
                    break;
            }
        }


        private void panelCustomers_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button_save_click(object sender, EventArgs e)
        {
            switch (selectedTable)
            {
                case "Покупатели":
                    if (string.IsNullOrWhiteSpace(textBox_last_name.Text) ||
                        string.IsNullOrWhiteSpace(textBox_first_name.Text) ||
                        string.IsNullOrWhiteSpace(textBox_middle_name.Text) ||
                        string.IsNullOrWhiteSpace(textBox1_address.Text) ||
                        string.IsNullOrWhiteSpace(textBox_Email.Text) ||
                        string.IsNullOrWhiteSpace(textBox_Login.Text) ||
                        string.IsNullOrWhiteSpace(textBox_password.Text))
                    {
                        MessageBox.Show("Заполните все обязательные поля покупателей!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _context.CustomersTable.Add(new Customers
                    {
                        last_name = textBox_last_name.Text,
                        first_name = textBox_first_name.Text,
                        middle_name = textBox_middle_name.Text,
                        birth_date = dateTimePicker_Birth_Date.Value.ToShortDateString(),
                        address = textBox1_address.Text,
                        email = textBox_Email.Text,
                        login = textBox_Login.Text,
                        password = textBox_password.Text
                    });
                    break;

                case "Курьеры":
                    if (string.IsNullOrWhiteSpace(textBox_last_name_couriers.Text) ||
                        string.IsNullOrWhiteSpace(textBox_first_name_couriers.Text) ||
                        string.IsNullOrWhiteSpace(contact_box.Text))
                    {
                        MessageBox.Show("Заполните все обязательные поля курьера!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _context.CouriersTable.Add(new couriers
                    {
                        last_name = textBox_last_name_couriers.Text,
                        first_name = textBox_first_name_couriers.Text,
                        middle_name = text_box_middle_name_couriers.Text,
                        contact = contact_box.Text
                    });
                    break;

                case "Товары":
                    if (string.IsNullOrWhiteSpace(name_products_products.Text) ||
                        string.IsNullOrWhiteSpace(comboBox_category.Text) ||
                        string.IsNullOrWhiteSpace(textBox_manufacturer_products.Text) ||
                        numericUpDown_price_products.Value <= 0)
                    {
                        MessageBox.Show("Заполните все поля товара и укажите цену больше 0!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _context.ProductsTable.Add(new products
                    {
                        name = name_products_products.Text,
                        category = comboBox_category.Text,
                        manufacturer = textBox_manufacturer_products.Text,
                        price = numericUpDown_price_products.Value,
                        specifications = richTextBox_specifications_products.Text
                    });
                    break;

                case "Заказы":
                    if (comboBox_customers_orders.SelectedValue == null ||
                        comboBox_courier_orders.SelectedValue == null ||
                        string.IsNullOrWhiteSpace(textBox_delivery_adress_orders.Text))
                    {
                        MessageBox.Show("Заполните все обязательные поля заказа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string selectedStatus = "Создан";
                    if (status_confirmed.Checked) selectedStatus = "Подтвержден";
                    else if (status_delivery.Checked) selectedStatus = "На доставке";
                    else if (status_complete.Checked) selectedStatus = "Выполнен";

                    _context.OrdersTable.Add(new orders
                    {
                        customer_id = (int)comboBox_customers_orders.SelectedValue,
                        courier_id = (int)comboBox_courier_orders.SelectedValue,
                        delivery_adrress = textBox_delivery_adress_orders.Text,
                        desired_date = dateTimePicker_desired_date_orders.Value.ToShortDateString(),
                        order_date = dateTimePicker_order_date_orders.Value.ToShortDateString(),
                        status = selectedStatus
                    });
                    break;

                case "Проданные товары":
                    if (comboBox_sold_products.SelectedValue == null ||
                        comboBox_id_order_sold_products.SelectedValue == null ||
                        numericUpDown1.Value <= 0 ||
                        numericUpDown_price_sold_sold_products.Value <= 0)
                    {
                        MessageBox.Show("Заполните все поля проданного товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _context.Sold_ProductsTable.Add(new sold_products
                    {
                        order_id = (int)comboBox_id_order_sold_products.SelectedValue,
                        product_id = (int)comboBox_sold_products.SelectedValue,
                        quantity = (int)numericUpDown1.Value,
                        sold_price = numericUpDown_price_sold_sold_products.Value,
                        sale_data = dateTimePicker_date_sold_sold_products.Value.ToShortDateString()
                    });
                    break;

                   

            }
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button_cancel_click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Отменить введённые изменения?",
                "Подтверждение отмены", 
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
                
        }

    }

}

  