using RestaurantMenu.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMenu
{
    public partial class FormIngredientManagement : Form
    {
        private readonly IngredientController _ingredientController;
        private bool _isUpdating;

        public FormIngredientManagement()
        {
            InitializeComponent();
            _ingredientController = new IngredientController();
            ConfigureTables();
            RefreshData();
        }

        private void ConfigureTables()
        {
            dgvIngredients.AllowUserToAddRows = false;
            dgvIngredients.AllowUserToDeleteRows = false;
            dgvIngredients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngredients.MultiSelect = false;

            dgvStock.AllowUserToAddRows = false;
            dgvStock.ReadOnly = true;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.ReadOnly = true;

            numPricePerKilogram.DecimalPlaces = 2;
            numPricePerKilogram.Minimum = 0;
            numPricePerKilogram.Maximum = 1000000;

            numStockQuantity.DecimalPlaces = 2;
            numStockQuantity.Minimum = 0.01m;
            numStockQuantity.Maximum = 100000000;
        }

        private void RefreshData()
        {
            _isUpdating = true;
            RefreshIngredients();
            RefreshStockTable();
            RefreshMovementTable();
            RefreshIngredientComboBox();
            _isUpdating = false;
        }

        private void RefreshIngredients()
        {
            dgvIngredients.Rows.Clear();
            string search = txtSearchIngredients.Text.Trim();

            foreach (Ingredient ingredient in _ingredientController.GetAllIngredients())
            {
                if (!string.IsNullOrWhiteSpace(search) &&
                    ingredient.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                int rowIndex = dgvIngredients.Rows.Add(
                    ingredient.Id,
                    ingredient.Name,
                    ingredient.PurchasePricePerKg.ToString("0.00"));

                dgvIngredients.Rows[rowIndex].Tag = ingredient;
            }
        }

        private void RefreshStockTable()
        {
            dgvStock.Rows.Clear();
            foreach (StockBalance balance in _ingredientController.GetAllStockBalances())
            {
                dgvStock.Rows.Add(
                    balance.Ingredient.Name,
                    balance.AvailableQuantityGrams.ToString("0.00"));
            }
        }

        private void RefreshMovementTable()
        {
            dgvHistory.Rows.Clear();
            foreach (StockMovement movement in _ingredientController.GetAllStockMovements()
                .OrderByDescending(item => item.Date))
            {
                dgvHistory.Rows.Add(
                    movement.Date.ToString("dd.MM.yyyy HH:mm:ss"),
                    movement.Ingredient.Name,
                    GetMovementTypeName(movement.Type),
                    movement.QuantityGrams.ToString("0.00"));
            }
        }

        private void RefreshIngredientComboBox()
        {
            Ingredient selectedIngredient = cmbStockIngredient.SelectedItem as Ingredient;
            cmbStockIngredient.DataSource = null;
            cmbStockIngredient.DataSource = _ingredientController.GetAllIngredients().ToList();
            cmbStockIngredient.DisplayMember = "Name";

            if (selectedIngredient != null)
                cmbStockIngredient.SelectedItem = selectedIngredient;
        }

        private string GetMovementTypeName(StockMovementType type)
        {
            switch (type)
            {
                case StockMovementType.Receipt: return "Поступление";
                case StockMovementType.WriteOff: return "Списание";
                case StockMovementType.Consumption: return "Расход";
                default: return "Неизвестная операция";
            }
        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            string name = txtIngredientName.Text.Trim();

            Ingredient createdIngredient;
            string errorMessage;

            bool success = _ingredientController.TryAddIngredient(
                name,
                numPricePerKilogram.Value.ToString(),
                out createdIngredient,
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage, "Ошибка добавления",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GlobalData.SaveData();
            txtIngredientName.Clear();
            numPricePerKilogram.Value = 0;
            RefreshData();

            MessageBox.Show("Ингредиент добавлен. Для него создан складской остаток.",
                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteIngredient_Click(object sender, EventArgs e)
        {
            if (dgvIngredients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            Ingredient ingredient = dgvIngredients.SelectedRows[0].Tag as Ingredient;
            if (ingredient == null)
                return;

            bool isUsed = GlobalData.Dishes.Any(dish =>
                dish.RecipeItems.Any(item => item.Ingredient == ingredient));

            if (isUsed)
            {
                MessageBox.Show("Нельзя удалить ингредиент, который используется в рецепте.",
                    "Удаление невозможно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StockBalance balance = GlobalData.GetStockBalance(ingredient);
            if (balance.OnHandQuantityGrams > 0 || balance.ReservedQuantityGrams > 0)
            {
                MessageBox.Show("Нельзя удалить ингредиент, пока он присутствует на складе.",
                    "Удаление невозможно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить ингредиент «" + ingredient.Name + "»?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            GlobalData.StockBalances.Remove(balance);
            GlobalData.Ingredients.Remove(ingredient);
            GlobalData.SaveData();
            RefreshData();
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            Ingredient ingredient = cmbStockIngredient.SelectedItem as Ingredient;
            if (ingredient == null)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            string errorMessage;
            bool success = _ingredientController.TryRegisterReceipt(
                ingredient, numStockQuantity.Value.ToString(),
                "Поступление через панель администратора", out errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage);
                return;
            }

            GlobalData.SaveData();
            RefreshData();
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            Ingredient ingredient = cmbStockIngredient.SelectedItem as Ingredient;
            if (ingredient == null)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            string errorMessage;
            bool success = _ingredientController.TryRegisterWriteOff(
                ingredient, numStockQuantity.Value.ToString(),
                "Списание через панель администратора", out errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage, "Ошибка списания",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GlobalData.SaveData();
            RefreshData();
        }

        private void txtSearchIngredients_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdating)
                RefreshIngredients();
        }

        private void dgvIngredients_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isUpdating || e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvIngredients.Rows[e.RowIndex];
            Ingredient ingredient = row.Tag as Ingredient;
            if (ingredient == null)
                return;

            string name = Convert.ToString(row.Cells[colIngredientName.Index].Value);
            string price = Convert.ToString(row.Cells[colIngredientPrice.Index].Value);

            string errorMessage;
            bool success = _ingredientController.TryUpdateIngredient(
                ingredient, name, price, out errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage, "Ошибка изменения",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshData();
                return;
            }

            GlobalData.SaveData();
            RefreshData();
        }

        private void dgvIngredients_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvIngredients.IsCurrentCellDirty)
                dgvIngredients.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
