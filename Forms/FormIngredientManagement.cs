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

        // Настраивает таблицы.
        private void ConfigureTables()
        {
            dgvIngredients.AllowUserToAddRows = false;
            dgvIngredients.AllowUserToDeleteRows = false;
            dgvIngredients.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvIngredients.MultiSelect = false;

            dgvStock.AllowUserToAddRows = false;
            dgvStock.ReadOnly = true;
            dgvStock.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.ReadOnly = true;

            numPricePerKilogram.DecimalPlaces = 2;
            numPricePerKilogram.Minimum = 0;
            numPricePerKilogram.Maximum = 1000000;

            numStockQuantity.DecimalPlaces = 2;
            numStockQuantity.Minimum = 0.01m;
            numStockQuantity.Maximum = 100000000;
        }

        // Обновляет все таблицы.
        private void RefreshData()
        {
            _isUpdating = true;

            RefreshIngredients();
            RefreshStockTable();
            RefreshMovementTable();
            RefreshIngredientComboBox();

            _isUpdating = false;
        }

        // Загружает список ингредиентов.
        private void RefreshIngredients()
        {
            dgvIngredients.Rows.Clear();

            string search = txtSearchIngredients.Text.Trim();

            foreach (Ingredient ingredient
                in _ingredientController.GetAllIngredients())
            {
                if (!string.IsNullOrWhiteSpace(search) &&
                    ingredient.Name.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                int rowIndex = dgvIngredients.Rows.Add(
                    ingredient.Id,
                    ingredient.Name,
                    ingredient.PurchasePricePerKg.ToString("0.00"));

                dgvIngredients.Rows[rowIndex].Tag = ingredient;
            }
        }

        // Загружает остатки на складе.
        private void RefreshStockTable()
        {
            dgvStock.Rows.Clear();

            foreach (StockBalance balance
                in _ingredientController.GetAllStockBalances())
            {
                dgvStock.Rows.Add(
                    balance.Ingredient.Name,
                    balance.AvailableQuantityGrams.ToString("0.00"));
            }
        }

        // Загружает историю складских операций.
        private void RefreshMovementTable()
        {
            dgvHistory.Rows.Clear();

            foreach (StockMovement movement
                in _ingredientController.GetAllStockMovements()
                    .OrderByDescending(item => item.Date))
            {
                dgvHistory.Rows.Add(
                    movement.Date.ToString("dd.MM.yyyy HH:mm:ss"),
                    movement.Ingredient.Name,
                    GetMovementTypeName(movement.Type),
                    movement.QuantityGrams.ToString("0.00"));
            }
        }

        // Обновляет список ингредиентов для складской операции.
        private void RefreshIngredientComboBox()
        {
            Ingredient selectedIngredient =
                cmbStockIngredient.SelectedItem as Ingredient;

            cmbStockIngredient.DataSource = null;
            cmbStockIngredient.DataSource =
                _ingredientController.GetAllIngredients().ToList();

            cmbStockIngredient.DisplayMember = "Name";

            if (selectedIngredient != null)
                cmbStockIngredient.SelectedItem = selectedIngredient;
        }

        // Возвращает название типа складской операции.
        private string GetMovementTypeName(StockMovementType type)
        {
            switch (type)
            {
                case StockMovementType.Receipt:
                    return "Поступление";

                case StockMovementType.WriteOff:
                    return "Списание";

                case StockMovementType.Consumption:
                    return "Расход";

                default:
                    return "Неизвестная операция";
            }
        }

        // Создаёт диалог для ввода названия ингредиента.
        private string ShowNameDialog()
        {
            using (Form dialog = new Form())
            using (Label label = new Label())
            using (TextBox textBox = new TextBox())
            using (Button acceptButton = new Button())
            using (Button cancelButton = new Button())
            {
                dialog.Text = "Новый ингредиент";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.ClientSize = new Size(350, 130);
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;

                label.Text = "Название ингредиента:";
                label.SetBounds(12, 12, 320, 22);

                textBox.SetBounds(12, 40, 326, 25);

                acceptButton.Text = "Добавить";
                acceptButton.DialogResult = DialogResult.OK;
                acceptButton.SetBounds(80, 82, 100, 30);

                cancelButton.Text = "Отмена";
                cancelButton.DialogResult = DialogResult.Cancel;
                cancelButton.SetBounds(190, 82, 100, 30);

                dialog.Controls.AddRange(new Control[]
                {
                    label,
                    textBox,
                    acceptButton,
                    cancelButton
                });

                dialog.AcceptButton = acceptButton;
                dialog.CancelButton = cancelButton;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    return textBox.Text.Trim();

                return null;
            }
        }

        // Добавляет новый ингредиент.
        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            string name = ShowNameDialog();

            if (string.IsNullOrWhiteSpace(name))
                return;

            Ingredient createdIngredient;
            string errorMessage;

            bool success = _ingredientController.TryAddIngredient(
                name,
                numPricePerKilogram.Value.ToString(),
                out createdIngredient,
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка добавления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshData();

            MessageBox.Show(
                "Ингредиент добавлен. Для него создан складской остаток.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Удаляет выбранный ингредиент.
        private void btnDeleteIngredient_Click(object sender, EventArgs e)
        {
            if (dgvIngredients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            Ingredient ingredient =
                dgvIngredients.SelectedRows[0].Tag as Ingredient;

            if (ingredient == null)
                return;

            bool isUsed = GlobalData.Dishes.Any(dish =>
                dish.RecipeItems.Any(item =>
                    item.Ingredient == ingredient));

            if (isUsed)
            {
                MessageBox.Show(
                    "Нельзя удалить ингредиент, который используется в рецепте.",
                    "Удаление невозможно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            StockBalance balance =
                GlobalData.GetStockBalance(ingredient);

            if (balance.OnHandQuantityGrams > 0 ||
                balance.ReservedQuantityGrams > 0)
            {
                MessageBox.Show(
                    "Нельзя удалить ингредиент, пока он присутствует на складе.",
                    "Удаление невозможно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить ингредиент «" + ingredient.Name + "»?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            GlobalData.StockBalances.Remove(balance);
            GlobalData.Ingredients.Remove(ingredient);

            GlobalData.SaveData();

            RefreshData();
        }

        // Выполняет поступление ингредиента.
        private void btnStockIn_Click(object sender, EventArgs e)
        {
            Ingredient ingredient =
                cmbStockIngredient.SelectedItem as Ingredient;

            if (ingredient == null)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            string errorMessage;

            bool success = _ingredientController.TryRegisterReceipt(
                ingredient,
                numStockQuantity.Value.ToString(),
                "Поступление через панель администратора",
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage);
                return;
            }

            GlobalData.SaveData();
            RefreshData();
        }

        // Выполняет списание ингредиента.
        private void btnStockOut_Click(object sender, EventArgs e)
        {
            Ingredient ingredient =
                cmbStockIngredient.SelectedItem as Ingredient;

            if (ingredient == null)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            string errorMessage;

            bool success = _ingredientController.TryRegisterWriteOff(
                ingredient,
                numStockQuantity.Value.ToString(),
                "Списание через панель администратора",
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка списания",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            GlobalData.SaveData();
            RefreshData();
        }

        // Обновляет список при поиске.
        private void txtSearchIngredients_TextChanged(
            object sender,
            EventArgs e)
        {
            if (_isUpdating)
                return;

            RefreshIngredients();
        }

        // Сохраняет изменение названия или цены.
        private void dgvIngredients_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (_isUpdating || e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvIngredients.Rows[e.RowIndex];

            Ingredient ingredient = row.Tag as Ingredient;

            if (ingredient == null)
                return;

            string name =
                Convert.ToString(row.Cells[colIngredientName.Index].Value);

            string price =
                Convert.ToString(row.Cells[colIngredientPrice.Index].Value);

            string errorMessage;

            bool success = _ingredientController.TryUpdateIngredient(
                ingredient,
                name,
                price,
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка изменения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                RefreshData();
                return;
            }

            GlobalData.SaveData();
            RefreshData();
        }

        // Фиксирует ввод в ячейке таблицы.
        private void dgvIngredients_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (dgvIngredients.IsCurrentCellDirty)
            {
                dgvIngredients.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        // Закрывает форму.
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
