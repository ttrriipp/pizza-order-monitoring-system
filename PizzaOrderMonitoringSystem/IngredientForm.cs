using System;
using System.Windows.Forms;

namespace PizzaOrderMonitoringSystem
{
    public partial class IngredientForm : Form
    {
        private readonly IngredientInput _ingredient;

        public IngredientForm()
            : this(null)
        {
        }

        public IngredientForm(IngredientRecord ingredient)
        {
            _ingredient = ingredient == null
                ? new IngredientInput()
                : new IngredientInput
                {
                    Id = ingredient.Id,
                    Name = ingredient.Name,
                    Category = ingredient.Category,
                    QuantityInStock = ingredient.QuantityInStock,
                    UnitPrice = ingredient.UnitPrice,
                    ReorderLevel = ingredient.ReorderLevel
                };
            InitializeComponent();
        }

        public IngredientInput Ingredient
        {
            get { return _ingredient; }
        }

        private void IngredientForm_Load(object sender, EventArgs e)
        {
            Text = _ingredient.Id == 0 ? "Add Ingredient" : "Edit Ingredient";
            txtName.Text = _ingredient.Name;
            txtCategory.Text = _ingredient.Category;
            numQuantity.Value = Clamp(numQuantity, _ingredient.QuantityInStock);
            numUnitPrice.Value = Clamp(numUnitPrice, _ingredient.UnitPrice);
            numReorderLevel.Value = Clamp(numReorderLevel, _ingredient.ReorderLevel);
        }

        private static decimal Clamp(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }

            if (value > control.Maximum)
            {
                return control.Maximum;
            }

            return value;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show(this, "Name and category are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _ingredient.Name = txtName.Text.Trim();
            _ingredient.Category = txtCategory.Text.Trim();
            _ingredient.QuantityInStock = numQuantity.Value;
            _ingredient.UnitPrice = numUnitPrice.Value;
            _ingredient.ReorderLevel = numReorderLevel.Value;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
