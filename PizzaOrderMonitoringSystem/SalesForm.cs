using System;
using System.Linq;
using System.Windows.Forms;

namespace PizzaOrderMonitoringSystem
{
    public partial class SalesForm : Form
    {
        private readonly SalesService _salesService = new SalesService();

        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;
            LoadSales();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadSales();
        }

        private void LoadSales()
        {
            SalesSummary summary = _salesService.GetSalesSummary(dtpFrom.Value.Date, dtpTo.Value.Date);
            dgvSales.DataSource = summary.Orders
                .Select(order => new
                {
                    order.Id,
                    order.CustomerName,
                    order.OrderType,
                    order.Items,
                    order.TotalAmount,
                    CreatedAt = order.CreatedAt.ToString("g"),
                    order.Status
                })
                .ToList();

            lblRevenueValue.Text = summary.TotalRevenue.ToString("C");
            lblBestSellerValue.Text = summary.BestSeller;
        }
    }
}
