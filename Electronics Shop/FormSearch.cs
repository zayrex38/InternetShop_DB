using Electronics_Shop.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronics_Shop
{
    public partial class FormSearch : Form
    {
        private readonly ElectronicShopContext _context;

        public string SelectedTable { get; private set; }
        public object SearchResult { get; private set; }

        public FormSearch(string currentTable, ElectronicShopContext context)
        {
            InitializeComponent();
            _context = context;

            comboBoxTables_why_BD.SelectedIndexChanged -= comboBoxTables_why_BD_SelectedIndexChanged;
            comboBoxTables_why_BD.SelectedIndexChanged += comboBoxTables_why_BD_SelectedIndexChanged;


            comboBoxTables_why_BD.SelectedItem = currentTable;
            SetupPanel();
        }

        private void comboBoxTables_why_BD_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetupPanel();
        }

        private void SetupPanel()
        {
            panelCustomers.Visible = false;
            panel_couries.Visible = false;
            panel_orders.Visible = false;
            panel_products.Visible = false;
            panel_sold_products.Visible = false;

            switch (comboBoxTables_why_BD.Text)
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
                    comboBox_customers_orders.SelectedIndex = -1;

                    comboBox_courier_orders.DataSource = _context.CouriersTable.ToList();
                    comboBox_courier_orders.DisplayMember = "last_name";
                    comboBox_courier_orders.ValueMember = "courier_id";
                    comboBox_courier_orders.SelectedIndex = -1;
                    break;

                case "Товары":
                    panel_products.Visible = true;
                    comboBox_category.SelectedIndex = -1;
                    break;

                case "Проданные товары":
                    panel_sold_products.Visible = true;
                    comboBox_sold_products.DataSource = _context.ProductsTable.ToList();
                    comboBox_sold_products.DisplayMember = "name";
                    comboBox_sold_products.ValueMember = "id";
                    comboBox_sold_products.SelectedIndex = -1;

                    comboBox_id_order_sold_products.DataSource = _context.OrdersTable.ToList();
                    comboBox_id_order_sold_products.DisplayMember = "id";
                    comboBox_id_order_sold_products.ValueMember = "id";
                    comboBox_id_order_sold_products.SelectedIndex = -1;
                    break;
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            SelectedTable = comboBoxTables_why_BD.Text;

            switch (SelectedTable)
            {
                case "Покупатели":
                    IQueryable<Customers> customersQuery = _context.CustomersTable;

                    if (!string.IsNullOrWhiteSpace(textBox_last_name.Text))
                        customersQuery = customersQuery.Where(c => c.last_name.Contains(textBox_last_name.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_first_name.Text))
                        customersQuery = customersQuery.Where(c => c.first_name.Contains(textBox_first_name.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_middle_name.Text))
                        customersQuery = customersQuery.Where(c => c.middle_name.Contains(textBox_middle_name.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox1_address.Text))
                        customersQuery = customersQuery.Where(c => c.address.Contains(textBox1_address.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_Email.Text))
                        customersQuery = customersQuery.Where(c => c.email.Contains(textBox_Email.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_Login.Text))
                        customersQuery = customersQuery.Where(c => c.login.Contains(textBox_Login.Text.Trim()));

                    SearchResult = customersQuery.ToList();
                    break;

                case "Курьеры":
                    IQueryable<couriers> couriersQuery = _context.CouriersTable;

                    if (!string.IsNullOrWhiteSpace(textBox_last_name_couriers.Text))
                        couriersQuery = couriersQuery.Where(c => c.last_name.Contains(textBox_last_name_couriers.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_first_name_couriers.Text))
                        couriersQuery = couriersQuery.Where(c => c.first_name.Contains(textBox_first_name_couriers.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(text_box_middle_name_couriers.Text))
                        couriersQuery = couriersQuery.Where(c => c.middle_name.Contains(text_box_middle_name_couriers.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(contact_box.Text))
                        couriersQuery = couriersQuery.Where(c => c.contact.Contains(contact_box.Text.Trim()));

                    SearchResult = couriersQuery.ToList();
                    break;

                case "Товары":
                    IQueryable<products> productsQuery = _context.ProductsTable;

                    if (!string.IsNullOrWhiteSpace(name_products_products.Text))
                        productsQuery = productsQuery.Where(p => p.name.Contains(name_products_products.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(comboBox_category.Text))
                        productsQuery = productsQuery.Where(p => p.category == comboBox_category.Text);
                    if (!string.IsNullOrWhiteSpace(textBox_manufacturer_products.Text))
                        productsQuery = productsQuery.Where(p => p.manufacturer.Contains(textBox_manufacturer_products.Text.Trim()));
                    if (numericUpDown_price_products.Value > 0)
                        productsQuery = productsQuery.Where(p => p.price == numericUpDown_price_products.Value);
                    if (!string.IsNullOrWhiteSpace(richTextBox_specifications_products.Text))
                        productsQuery = productsQuery.Where(p => p.specifications.Contains(richTextBox_specifications_products.Text.Trim()));

                    SearchResult = productsQuery.ToList();
                    break;

                case "Заказы":
                    IQueryable<orders> ordersQuery = _context.OrdersTable;

                    if (comboBox_customers_orders.SelectedValue != null)
                        ordersQuery = ordersQuery.Where(o => o.customer_id == (int)comboBox_customers_orders.SelectedValue);
                    if (comboBox_courier_orders.SelectedValue != null)
                        ordersQuery = ordersQuery.Where(o => o.courier_id == (int)comboBox_courier_orders.SelectedValue);
                    if (!string.IsNullOrWhiteSpace(textBox_delivery_adress_orders.Text))
                        ordersQuery = ordersQuery.Where(o => o.delivery_adrress.Contains(textBox_delivery_adress_orders.Text.Trim()));

                    if (status_create.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "Создан");
                    else if (status_confirmed.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "Подтвержден");
                    else if (status_delivery.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "На доставке");
                    else if (status_complete.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "Выполнен");

                    SearchResult = ordersQuery.ToList();
                    break;

                case "Проданные товары":
                    IQueryable<sold_products> soldQuery = _context.Sold_ProductsTable;

                    if (comboBox_sold_products.SelectedValue != null)
                        soldQuery = soldQuery.Where(s => s.product_id == (int)comboBox_sold_products.SelectedValue);
                    if (comboBox_id_order_sold_products.SelectedValue != null)
                        soldQuery = soldQuery.Where(s => s.order_id == (int)comboBox_id_order_sold_products.SelectedValue);
                    if (numericUpDown1.Value > 0)
                        soldQuery = soldQuery.Where(s => s.quantity == (int)numericUpDown1.Value);
                    if (numericUpDown_price_sold_sold_products.Value > 0)
                        soldQuery = soldQuery.Where(s => s.sold_price == numericUpDown_price_sold_sold_products.Value);

                    SearchResult = soldQuery.ToList();
                    break;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void search_button_click_Click(object sender, EventArgs e)
        {
            SelectedTable = comboBoxTables_why_BD.Text;

            switch (SelectedTable)
            {
                case "Покупатели":
                    IQueryable<Customers> customersQuery = _context.CustomersTable;

                    if (!string.IsNullOrWhiteSpace(textBox_last_name.Text))
                        customersQuery = customersQuery.Where(c => c.last_name.Contains(textBox_last_name.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_first_name.Text))
                        customersQuery = customersQuery.Where(c => c.first_name.Contains(textBox_first_name.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_middle_name.Text))
                        customersQuery = customersQuery.Where(c => c.middle_name.Contains(textBox_middle_name.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox1_address.Text))
                        customersQuery = customersQuery.Where(c => c.address.Contains(textBox1_address.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_Email.Text))
                        customersQuery = customersQuery.Where(c => c.email.Contains(textBox_Email.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_Login.Text))
                        customersQuery = customersQuery.Where(c => c.login.Contains(textBox_Login.Text.Trim()));

                    SearchResult = customersQuery.ToList();
                    break;

                case "Курьеры":
                    IQueryable<couriers> couriersQuery = _context.CouriersTable;

                    if (!string.IsNullOrWhiteSpace(textBox_last_name_couriers.Text))
                        couriersQuery = couriersQuery.Where(c => c.last_name.Contains(textBox_last_name_couriers.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(textBox_first_name_couriers.Text))
                        couriersQuery = couriersQuery.Where(c => c.first_name.Contains(textBox_first_name_couriers.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(text_box_middle_name_couriers.Text))
                        couriersQuery = couriersQuery.Where(c => c.middle_name.Contains(text_box_middle_name_couriers.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(contact_box.Text))
                        couriersQuery = couriersQuery.Where(c => c.contact.Contains(contact_box.Text.Trim()));

                    SearchResult = couriersQuery.ToList();
                    break;

                case "Товары":
                    IQueryable<products> productsQuery = _context.ProductsTable;

                    if (!string.IsNullOrWhiteSpace(name_products_products.Text))
                        productsQuery = productsQuery.Where(p => p.name.Contains(name_products_products.Text.Trim()));
                    if (!string.IsNullOrWhiteSpace(comboBox_category.Text))
                        productsQuery = productsQuery.Where(p => p.category == comboBox_category.Text);
                    if (!string.IsNullOrWhiteSpace(textBox_manufacturer_products.Text))
                        productsQuery = productsQuery.Where(p => p.manufacturer.Contains(textBox_manufacturer_products.Text.Trim()));
                    if (numericUpDown_price_products.Value > 0)
                        productsQuery = productsQuery.Where(p => p.price == numericUpDown_price_products.Value);
                    if (!string.IsNullOrWhiteSpace(richTextBox_specifications_products.Text))
                        productsQuery = productsQuery.Where(p => p.specifications.Contains(richTextBox_specifications_products.Text.Trim()));

                    SearchResult = productsQuery.ToList();
                    break;

                case "Заказы":
                    IQueryable<orders> ordersQuery = _context.OrdersTable;

                    if (comboBox_customers_orders.SelectedValue != null)
                        ordersQuery = ordersQuery.Where(o => o.customer_id == (int)comboBox_customers_orders.SelectedValue);
                    if (comboBox_courier_orders.SelectedValue != null)
                        ordersQuery = ordersQuery.Where(o => o.courier_id == (int)comboBox_courier_orders.SelectedValue);
                    if (!string.IsNullOrWhiteSpace(textBox_delivery_adress_orders.Text))
                        ordersQuery = ordersQuery.Where(o => o.delivery_adrress.Contains(textBox_delivery_adress_orders.Text.Trim()));

                    if (status_create.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "Создан");
                    else if (status_confirmed.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "Подтвержден");
                    else if (status_delivery.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "На доставке");
                    else if (status_complete.Checked)
                        ordersQuery = ordersQuery.Where(o => o.status == "Выполнен");

                    SearchResult = ordersQuery.ToList();
                    break;

                case "Проданные товары":
                    IQueryable<sold_products> soldQuery = _context.Sold_ProductsTable;

                    if (comboBox_sold_products.SelectedValue != null)
                        soldQuery = soldQuery.Where(s => s.product_id == (int)comboBox_sold_products.SelectedValue);
                    if (comboBox_id_order_sold_products.SelectedValue != null)
                        soldQuery = soldQuery.Where(s => s.order_id == (int)comboBox_id_order_sold_products.SelectedValue);
                    if (numericUpDown1.Value > 0)
                        soldQuery = soldQuery.Where(s => s.quantity == (int)numericUpDown1.Value);
                    if (numericUpDown_price_sold_sold_products.Value > 0)
                        soldQuery = soldQuery.Where(s => s.sold_price == numericUpDown_price_sold_sold_products.Value);

                    SearchResult = soldQuery.ToList();
                    break;
            }
        }
    }
}   