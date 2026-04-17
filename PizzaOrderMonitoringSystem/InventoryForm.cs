using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PizzaOrderMonitoringSystem
{
    public partial class InventoryForm : Form
    {
        private readonly AppSession _session;
        private readonly InventoryService _inventoryService = new InventoryService();

        public InventoryForm(AppSession session)
        {
            _session = session;
            InitializeComponent();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            Text = _session.IsAdmin ? "Inventory Management" : "Inventory Overview";
            btnAdd.Enabled = _session.IsAdmin;
            btnEdit.Enabled = _session.IsAdmin;
            btnDelete.Enabled = _session.IsAdmin;
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            var ingredients = _inventoryService.GetIngredients()
                .Select(item => new
                {
                    item.Id,
                    item.Name,
                    item.Category,
                    QuantityInStock = item.QuantityInStock,
                    UnitPrice = item.UnitPrice,
                    ReorderLevel = item.ReorderLevel,
                    Status = item.IsLowStock ? "Low Stock" : "OK"
                })
                .ToList();

            dgvIngredients.DataSource = ingredients;

            foreach (DataGridViewRow row in dgvIngredients.Rows)
            {
                if (row.Cells["Status"].Value != null && row.Cells["Status"].Value.ToString() == "Low Stock")
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private int? GetSelectedIngredientId()
        {
            if (dgvIngredients.CurrentRow == null)
            {
                return null;
            }

            return Convert.ToInt32(dgvIngredients.CurrentRow.Cells["Id"].Value);
        }

        private IngredientRecord GetSelectedIngredient()
        {
            int? ingredientId = GetSelectedIngredientId();
            if (!ingredientId.HasValue)
            {
                return null;
            }

            return _inventoryService.GetIngredients().FirstOrDefault(item => item.Id == ingredientId.Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (IngredientForm form = new IngredientForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ShowLowStockMessage(_inventoryService.SaveIngredient(form.Ingredient));
                    LoadIngredients();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            IngredientRecord ingredient = GetSelectedIngredient();
            if (ingredient == null)
            {
                MessageBox.Show(this, "Select an ingredient to edit.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (IngredientForm form = new IngredientForm(ingredient))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ShowLowStockMessage(_inventoryService.SaveIngredient(form.Ingredient));
                    LoadIngredients();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? ingredientId = GetSelectedIngredientId();
            if (!ingredientId.HasValue)
            {
                MessageBox.Show(this, "Select an ingredient to delete.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, "Delete the selected ingredient?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ShowLowStockMessage(_inventoryService.DeleteIngredient(ingredientId.Value));
                LoadIngredients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowLowStockMessage(System.Collections.Generic.List<IngredientRecord> lowStockItems)
        {
            if (lowStockItems.Count == 0)
            {
                return;
            }

            MessageBox.Show(
                this,
                "Low stock ingredients: " + string.Join(", ", lowStockItems.Select(item => item.Name)),
                "Low Stock Alert",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
