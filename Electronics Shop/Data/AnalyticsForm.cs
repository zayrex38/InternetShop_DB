using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronics_Shop.Data
{
    public partial class AnalyticsForm : Form
    {
        private readonly ElectronicShopContext _context;

        public AnalyticsForm(ElectronicShopContext context)
        {
            InitializeComponent();
            _context = context;

            BuildQuantityColumnChart();
            BuildPieChart();

        }

        private void BuildQuantityColumnChart()
        {
            var SoldData = _context.Sold_ProductsTable
                .GroupBy(s => s.product_id)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalQuantity = g.Sum(s => s.quantity)
                })
                .ToList();

            var products = _context.ProductsTable
                .OrderBy(p => p.name)
                .ToList();

            var productNames = products
                .Select(p => p.name)
                .ToList();

            var quantities = products
                .Select(p => SoldData.FirstOrDefault(d => d.ProductId == p.id)?.TotalQuantity ?? 0)
                .Select(p => (double)p)
                .ToList();

            ISeries[] quantitySeries =
            {
                new ColumnSeries<double>
                {
                    Name  = "Количество продаж (шт.)",
                    Values = quantities
                }
            };

            Axis[] productAxis =
            {
                new Axis
                {
                    Labels = productNames,
                    LabelsRotation = 15
                }
            };

            cartesianChart2.Series = quantitySeries;
            cartesianChart2.XAxes = productAxis;
        }

        private void BuildPieChart()
        {
            var revenueData = _context.Sold_ProductsTable
                .GroupBy(s => s.product_id)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalRevenue = g.Sum(s => (double)(s.quantity * s.sold_price))
                })
                .ToList();

            var products = _context.ProductsTable
                .ToList();

            var revenueSeries = revenueData
                .Select(d => new PieSeries<double>
                {
                    Name = products.FirstOrDefault(p => p.id == d.ProductId)?.name ?? "Товар",
                    Values = new[] { d.TotalRevenue }
                })
                .ToArray();

            pieChart1.Series = revenueSeries;
            pieChart1.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
