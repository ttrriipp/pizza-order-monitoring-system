using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace PizzaOrderMonitoringSystem
{
    public partial class DashboardForm : Form
    {
        private readonly AppSession _session;
        private readonly DashboardService _dashboardService = new DashboardService();

        public DashboardForm(AppSession session)
        {
            _session = session;
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = string.Format("Welcome, {0}", _session.Username);
            lblRole.Text = _session.Role;
            btnInventory.Enabled = _session.IsAdmin;
            btnSales.Enabled = _session.IsAdmin;
            RefreshDashboard();
            AppEvents.DataChanged += AppEvents_DataChanged;
            refreshTimer.Start();
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            AppEvents.DataChanged -= AppEvents_DataChanged;
        }

        private void AppEvents_DataChanged(object sender, EventArgs e)
        {
            if (IsDisposed)
            {
                return;
            }

            BeginInvoke((MethodInvoker)RefreshDashboard);
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            DashboardSnapshot snapshot = _dashboardService.GetSnapshot();

            lblRevenueValue.Text = snapshot.TotalRevenue.ToString("C");
            lblOrdersValue.Text = snapshot.CompletedOrders.ToString();

            dgvLowStock.DataSource = snapshot.LowStockItems
                .Select(item => new
                {
                    item.Name,
                    item.Category,
                    Stock = item.QuantityInStock,
                    ReorderLevel = item.ReorderLevel
                })
                .ToList();
            ConfigureLowStockGrid();

            pnlAlert.BackColor = snapshot.LowStockItems.Count > 0 ? Color.MistyRose : Color.Honeydew;
            lblAlertTitle.Text = snapshot.LowStockItems.Count > 0 ? "Low Stock Alert" : "Stock Status";
            lblAlertMessage.Text = snapshot.LowStockItems.Count > 0
                ? string.Format("{0} ingredient(s) need restocking.", snapshot.LowStockItems.Count)
                : "Inventory levels are healthy.";

            UpdateSalesChart(snapshot.TopProducts);
        }

        private void UpdateSalesChart(IReadOnlyList<ProductSalesPoint> topProducts)
        {
            if (topProducts == null || topProducts.Count == 0)
            {
                salesChart.Series = Array.Empty<ISeries>();
                salesChart.XAxes = new Axis[] { new Axis() };
                salesChart.YAxes = new Axis[] { new Axis() };
                return;
            }

            string[] labels = topProducts.Select(p => p.ProductName).ToArray();
            SKColor[] palette = new SKColor[]
            {
                SKColors.Firebrick,
                SKColors.SteelBlue,
                SKColors.SeaGreen,
                SKColors.DarkOrange,
                SKColors.MediumPurple,
                SKColors.Goldenrod
            };

            List<ISeries> series = new List<ISeries>();
            for (int i = 0; i < topProducts.Count; i++)
            {
                int[] values = new int[topProducts.Count];
                values[i] = topProducts[i].QuantitySold;

                series.Add(new ColumnSeries<int>
                {
                    Name = topProducts[i].ProductName,
                    Values = values,
                    Fill = new SolidColorPaint(palette[i % palette.Length]),
                    MaxBarWidth = 48
                });
            }

            salesChart.LegendPosition = LegendPosition.Hidden;
            salesChart.Series = series.ToArray();
            salesChart.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels,
                    LabelsRotation = -20
                }
            };
            salesChart.YAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0
                }
            };
        }

        private void ConfigureLowStockGrid()
        {
            if (dgvLowStock.Columns.Count < 4)
            {
                return;
            }

            dgvLowStock.Columns["Name"].HeaderText = "Name";
            dgvLowStock.Columns["Category"].HeaderText = "Category";
            dgvLowStock.Columns["Stock"].HeaderText = "Stock";
            dgvLowStock.Columns["ReorderLevel"].HeaderText = "Reorder Level";

            dgvLowStock.Columns["Name"].FillWeight = 36;
            dgvLowStock.Columns["Category"].FillWeight = 28;
            dgvLowStock.Columns["Stock"].FillWeight = 18;
            dgvLowStock.Columns["ReorderLevel"].FillWeight = 18;
        }

        private void btnProcessOrder_Click(object sender, EventArgs e)
        {
            using (OrderForm form = new OrderForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            using (InventoryForm form = new InventoryForm(_session))
            {
                form.ShowDialog(this);
            }
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            using (SalesForm form = new SalesForm())
            {
                form.ShowDialog(this);
            }
        }
    }
}
