using Electronics_Shop.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using FastReport;
using FastReport.Export.PdfSimple;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;

namespace Electronics_Shop
{
    public partial class FormReport : Form
    {
        private readonly ElectronicShopContext _context;
        public FormReport(ElectronicShopContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void comboBoxCategory_report_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label_report_Click(object sender, EventArgs e)
        {

        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            comboBoxCategory_report.DataSource = _context.ProductsTable
                .Select(x => x.category)
                .Distinct()
                .ToList();
        }

        private void button_create_report_Click(object sender, EventArgs e)
        {
            if (comboBoxCategory_report.SelectedItem == null)
            {
                MessageBox.Show("Вы не выбрали категорию");
                return;
            }

            var categoryName = comboBoxCategory_report.SelectedItem.ToString();

            var products = _context.ProductsTable
                .Where(x => x.category == categoryName)
                .Select(x => new
                {
                    Id = x.id,
                    Name = x.name,
                    Manufacturer = x.manufacturer,
                    Price = x.price.ToString()
                })
                .ToList();

            using Report report = new();
            report.Load("products.frx");

            report.RegisterData(products, "Products");
            report.SetParameterValue("CategoryName", categoryName);

            report.Prepare();
            report.SavePrepared("prepared_products.fpx");

            PDFSimpleExport pdfExport = new();

            var pdfDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "pdf");
            Directory.CreateDirectory(pdfDirectory);
            var pdfPath = Path.Combine(pdfDirectory,
                $"{DateTime.Now:yyyy-MM-dd_HH_mm_ss_fff}_report.pdf");
            pdfExport.Export(report, pdfPath);

            ProcessStartInfo startInfo = new();
            startInfo.FileName = "explorer.exe";
            startInfo.ArgumentList.Add(pdfDirectory);
            Process.Start(startInfo);

        }
    }
}
