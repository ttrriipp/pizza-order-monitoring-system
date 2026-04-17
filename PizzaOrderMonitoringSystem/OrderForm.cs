using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PizzaOrderMonitoringSystem
{
    public partial class OrderForm : Form
    {
        private readonly ProductService _productService = new ProductService();
        private readonly OrderService _orderService = new OrderService();
        private readonly List<OrderItemInput> _items = new List<OrderItemInput>();
        private List<ProductRecord> _products;

        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            cboOrderType.SelectedIndex = 0;
            numQuantity.Value = 1;
            _products = _productService.GetActiveProducts();
            cboProducts.DataSource = _products;
            cboProducts.DisplayMember = "Name";
            cboProducts.ValueMember = "Id";
            RefreshCart();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            ProductRecord product = cboProducts.SelectedItem as ProductRecord;
            if (product == null)
            {
                return;
            }

            OrderItemInput existingItem = _items.FirstOrDefault(item => item.ProductId == product.Id);
            if (existingItem == null)
            {
                _items.Add(new OrderItemInput
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = Convert.ToInt32(numQuantity.Value),
                    UnitPrice = product.Price
                });
            }
            else
            {
                existingItem.Quantity += Convert.ToInt32(numQuantity.Value);
            }

            RefreshCart();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvSummary.CurrentRow == null)
            {
                return;
            }

            int productId = Convert.ToInt32(dgvSummary.CurrentRow.Cells["ProductId"].Value);
            OrderItemInput item = _items.FirstOrDefault(cartItem => cartItem.ProductId == productId);
            if (item != null)
            {
                _items.Remove(item);
                RefreshCart();
            }
        }

        private void RefreshCart()
        {
            dgvSummary.DataSource = null;
            dgvSummary.DataSource = _items
                .Select(item => new
                {
                    item.ProductId,
                    Product = item.ProductName,
                    item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.LineTotal
                })
                .ToList();

            if (dgvSummary.Columns["ProductId"] != null)
            {
                dgvSummary.Columns["ProductId"].Visible = false;
            }

            lblTotalValue.Text = _items.Sum(item => item.LineTotal).ToString("C");
        }

        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            try
            {
                OrderResult result = _orderService.CompleteOrder(
                    txtCustomerName.Text,
                    cboOrderType.Text,
                    txtNotes.Text,
                    _items);

                MessageBox.Show(this, "Order #" + result.OrderId + " completed successfully.", "Order Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (result.LowStockItems.Count > 0)
                {
                    MessageBox.Show(
                        this,
                        "Low stock ingredients: " + string.Join(", ", result.LowStockItems.Select(item => item.Name)),
                        "Low Stock Alert",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                _items.Clear();
                txtCustomerName.Clear();
                txtNotes.Clear();
                cboOrderType.SelectedIndex = 0;
                numQuantity.Value = 1;
                RefreshCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Order Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
