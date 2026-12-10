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
        private IngredientController _ingredientController;

        public FormIngredientManagement()
        {
            InitializeComponent();

            _ingredientController = new IngredientController();

            ConfigureTables();

            btnAddIngredient.Click += btnAddIngredient_Click;
            btnUpdateIngredient.Click += btnUpdateIngredient_Click;
            btnReceipt.Click += btnReceipt_Click;
            btnWriteOff.Click += btnWriteOff_Click;
            btnClose.Click += btnClose_Click;

            lstIngredients.SelectedIndexChanged +=
                lstIngredients_SelectedIndexChanged;

            RefreshData();
        }

        private void ConfigureTables()
        {
            dgvStock.AutoGenerateColumns = false;
            dgvStock.ReadOnly = true;
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStock.Columns.Clear();

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Ингредиент"
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OnHand",
                HeaderText = "На складе, г"
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Reserved",
                HeaderText = "В резерве, г"
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Available",
                HeaderText = "Доступно, г"
            });

            dgvMovements.AutoGenerateColumns = false;
            dgvMovements.ReadOnly = true;
            dgvMovements.AllowUserToAddRows = false;
            dgvMovements.AllowUserToDeleteRows = false;
            dgvMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovements.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMovements.Columns.Clear();

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Date",
                HeaderText = "Дата"
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ingredient",
                HeaderText = "Ингредиент"
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Type",
                HeaderText = "Операция"
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Количество, г"
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                HeaderText = "Описание"
            });
        }

        private void RefreshData()
        {
            Ingredient selectedIngredient =
                lstIngredients.SelectedItem as Ingredient;

            lstIngredients.DataSource = null;
            lstIngredients.DataSource =
                _ingredientController.GetAllIngredients().ToList();

            lstIngredients.DisplayMember = "Name";

            if (selectedIngredient != null)
            {
                lstIngredients.SelectedItem = selectedIngredient;
            }

            RefreshStockTable();
            RefreshMovementTable();
        }

        private void RefreshStockTable()
        {
            var balances = _ingredientController
                .GetAllStockBalances()
                .Select(balance => new
                {
                    Name = balance.Ingredient.Name,
                    OnHand = balance.OnHandQuantityGrams,
                    Reserved = balance.ReservedQuantityGrams,
                    Available = balance.AvailableQuantityGrams
                })
                .ToList();

            dgvStock.DataSource = null;
            dgvStock.DataSource = balances;
        }

        private void RefreshMovementTable()
        {
            var movements = _ingredientController
                .GetAllStockMovements()
                .OrderByDescending(movement => movement.Date)
                .Select(movement => new
                {
                    Date = movement.Date.ToString("dd.MM.yyyy HH:mm:ss"),
                    Ingredient = movement.Ingredient.Name,
                    Type = GetMovementTypeName(movement.Type),
                    Quantity = movement.QuantityGrams,
                    Description = movement.Description
                })
                .ToList();

            dgvMovements.DataSource = null;
            dgvMovements.DataSource = movements;
        }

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

        private void lstIngredients_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            Ingredient ingredient =
                lstIngredients.SelectedItem as Ingredient;

            if (ingredient == null)
                return;

            txtIngredientName.Text = ingredient.Name;
            txtPurchasePrice.Text =
                ingredient.PurchasePricePerKg.ToString();
        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            bool success = _ingredientController.TryAddIngredient(
                txtIngredientName.Text,
                txtPurchasePrice.Text,
                out Ingredient createdIngredient,
                out string errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshData();
            lstIngredients.SelectedItem = createdIngredient;

            MessageBox.Show(
                "Ингредиент успешно добавлен!",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnUpdateIngredient_Click(object sender, EventArgs e)
        {
            Ingredient selectedIngredient =
                lstIngredients.SelectedItem as Ingredient;

            if (selectedIngredient == null)
            {
                MessageBox.Show("Выберите ингредиент для изменения!");
                return;
            }

            bool success = _ingredientController.TryUpdateIngredient(
                selectedIngredient,
                txtIngredientName.Text,
                txtPurchasePrice.Text,
                out string errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshData();

            MessageBox.Show(
                "Данные ингредиента успешно изменены!",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            Ingredient selectedIngredient =
                lstIngredients.SelectedItem as Ingredient;

            bool success = _ingredientController.TryRegisterReceipt(
                selectedIngredient,
                txtQuantity.Text,
                txtDescription.Text,
                out string errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshData();

            txtQuantity.Clear();
            txtDescription.Clear();

            MessageBox.Show("Поступление успешно зарегистрировано!");
        }

        private void btnWriteOff_Click(object sender, EventArgs e)
        {
            Ingredient selectedIngredient =
                lstIngredients.SelectedItem as Ingredient;

            bool success = _ingredientController.TryRegisterWriteOff(
                selectedIngredient,
                txtQuantity.Text,
                txtDescription.Text,
                out string errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshData();

            txtQuantity.Clear();
            txtDescription.Clear();

            MessageBox.Show("Списание успешно зарегистрировано!");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
