using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantMenu.Controller;

namespace RestaurantMenu
{
    public partial class FormRecipeManagement : Form
    {
        private RecipeController _recipeController;
        public FormRecipeManagement()
        {
            InitializeComponent();

            _recipeController = new RecipeController();

            ConfigureTable();
            LoadDishes();
            LoadIngredients();

            RefreshRecipe();
        }

        private void ConfigureTable()
        {
            dgvRecipe.AutoGenerateColumns = false;

            dgvRecipe.Columns.Clear();

            dgvRecipe.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IngredientName",
                HeaderText = "Ингредиент"
            });

            dgvRecipe.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Количество, г"
            });

            dgvRecipe.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PricePerKg",
                HeaderText = "Цена за кг, руб."
            });

            dgvRecipe.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cost",
                HeaderText = "Стоимость, руб."
            });
        }

        private void LoadDishes()
        {
            lstDishes.DataSource = null;
            lstDishes.DataSource = GlobalData.Dishes.ToList();
        }

        private void LoadIngredients()
        {
            cmbIngredients.DataSource = null;
            cmbIngredients.DataSource =
                _recipeController.GetAllIngredients().ToList();

            cmbIngredients.DisplayMember = "Name";
            cmbIngredients.SelectedIndex = -1;
        }

        private Dish GetSelectedDish()
        {
            return lstDishes.SelectedItem as Dish;
        }

        private RecipeItem GetSelectedRecipeItem()
        {
            if (dgvRecipe.CurrentRow == null)
                return null;

            return dgvRecipe.CurrentRow.Tag as RecipeItem;
        }

        private void RefreshRecipe()
        {
            Dish dish = GetSelectedDish();

            if (dish == null)
            {
                dgvRecipe.DataSource = null;
                lblCostPrice.Text = "Себестоимость: –";
                lblSellingPrice.Text = "Продажная цена: –";
                return;
            }

            var recipeData = dish.RecipeItems.Select(item => new
            {
                IngredientName = item.Ingredient.Name,
                Quantity = item.QuantityGrams,
                PricePerKg = item.Ingredient.PurchasePricePerKg,
                Cost = item.QuantityGrams / 1000m *
                       item.Ingredient.PurchasePricePerKg
            }).ToList();

            dgvRecipe.DataSource = null;
            dgvRecipe.DataSource = recipeData;

            for (int i = 0; i < dgvRecipe.Rows.Count; i++)
            {
                dgvRecipe.Rows[i].Tag = dish.RecipeItems[i];
            }

            lblCostPrice.Text =
                $"Себестоимость: {_recipeController.GetCostPrice(dish):F2} руб.";

            lblSellingPrice.Text =
                $"Продажная цена: {dish.Price:F2} руб.";
        }

        private void lstDishes_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            RefreshRecipe();
        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            Dish dish = GetSelectedDish();
            Ingredient ingredient =
                cmbIngredients.SelectedItem as Ingredient;

            if (dish == null)
            {
                MessageBox.Show("Сначала выберите блюдо!");
                return;
            }

            bool success = _recipeController.TryAddOrUpdateRecipeItem(
                dish,
                ingredient,
                txtQuantity.Text,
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

            RefreshRecipe();

            txtQuantity.Clear();
            cmbIngredients.SelectedIndex = -1;

            MessageBox.Show("Рецепт обновлён!");
        }

        private void btnRemoveIngredient_Click(object sender, EventArgs e)
        {
            Dish dish = GetSelectedDish();
            RecipeItem selectedItem = GetSelectedRecipeItem();

            if (dish == null)
            {
                MessageBox.Show("Выберите блюдо!");
                return;
            }

            if (selectedItem == null)
            {
                MessageBox.Show("Выберите ингредиент в рецепте!");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Удалить ингредиент «{selectedItem.Ingredient.Name}» из рецепта?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            bool success =
                _recipeController.TryRemoveRecipeItem(
                    dish,
                    selectedItem,
                    out string errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage);
                return;
            }

            RefreshRecipe();

            MessageBox.Show("Ингредиент удалён из рецепта!");
        }

        private void btnCheckRecipe_Click(object sender, EventArgs e)
        {
            Dish dish = GetSelectedDish();

            bool success =
                _recipeController.IsRecipeValid(
                    dish,
                    out string errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Проверка рецепта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                $"Рецепт блюда «{dish.Name}» заполнен корректно.\n" +
                $"Себестоимость: {dish.CostPrice:F2} руб.\n" +
                $"Продажная цена: {dish.Price:F2} руб.",
                "Результат проверки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
