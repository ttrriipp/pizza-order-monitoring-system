using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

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

            pnlAlert.BackColor = snapshot.LowStockItems.Count > 0 ? Color.MistyRose : Color.Honeydew;
            lblAlertTitle.Text = snapshot.LowStockItems.Count > 0 ? "Low Stock Alert" : "Stock Status";
            lblAlertMessage.Text = snapshot.LowStockItems.Count > 0
                ? string.Format("{0} ingredient(s) need restocking.", snapshot.LowStockItems.Count)
                : "Inventory levels are healthy.";

            salesChart.Series[0].Points.Clear();
            foreach (ProductSalesPoint point in snapshot.TopProducts)
            {
                DataPoint dataPoint = salesChart.Series[0].Points.Add(point.QuantitySold);
                dataPoint.AxisLabel = point.ProductName;
                dataPoint.Label = point.QuantitySold.ToString();
            }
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
