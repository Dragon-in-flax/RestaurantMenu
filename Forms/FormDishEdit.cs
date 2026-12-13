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
    public partial class FormDishEdit : Form
    {
        private readonly MenuController _menuController;
        private readonly Dish _originalDish;
        private readonly bool _isNew;

        private readonly List<RecipeItem> _draftRecipe =
            new List<RecipeItem>();

        public FormDishEdit()
            : this(null)
        {
        }

        public FormDishEdit(Dish dish)
        {
            InitializeComponent();

            _menuController = new MenuController();
            _originalDish = dish;
            _isNew = dish == null;

            LoadCategories();
            LoadIngredients();

            if (_isNew)
            {
                Text = "Добавление блюда";
                numPrice.Value = 0;
            }
            else
            {
                Text = "Редактирование блюда";

                txtName.Text = dish.Name;
                cmbCategory.SelectedItem = dish.Category;
                txtDescription.Text = dish.Composition;
                numPrice.Value = dish.Price;

                foreach (RecipeItem item in dish.RecipeItems)
                {
                    _draftRecipe.Add(
                        new RecipeItem(
                            item.Ingredient,
                            item.QuantityGrams));
                }
            }

            RefreshRecipe();

            numQuantity.Minimum = 0.1m;
            numQuantity.Maximum = 100000;
            numQuantity.DecimalPlaces = 1;

            numPrice.Minimum = 0;
            numPrice.Maximum = 1000000;
            numPrice.DecimalPlaces = 2;
        }

        // Загружает категории.
        private void LoadCategories()
        {
            cmbCategory.DataSource =
                _menuController.GetAllCategories().ToList();

            cmbCategory.DisplayMember = "Name";
            cmbCategory.SelectedIndex = -1;
        }

        // Загружает ингредиенты.
        private void LoadIngredients()
        {
            cmbIngredient.DataSource =
                GlobalData.Ingredients.ToList();

            cmbIngredient.DisplayMember = "Name";
            cmbIngredient.SelectedIndex = -1;
        }

        // Обновляет таблицу рецепта.
        private void RefreshRecipe()
        {
            dgvRecipe.Rows.Clear();

            foreach (RecipeItem item in _draftRecipe)
            {
                int rowIndex = dgvRecipe.Rows.Add(
                    item.Ingredient.Name,
                    item.QuantityGrams.ToString("0.0"),
                    item.Ingredient.PurchasePricePerKg.ToString("0.00"),
                    (item.QuantityGrams / 1000m *
                     item.Ingredient.PurchasePricePerKg).ToString("0.00"));

                dgvRecipe.Rows[rowIndex].Tag = item;
            }

            decimal costPrice = 0;

            foreach (RecipeItem item in _draftRecipe)
            {
                costPrice += item.QuantityGrams / 1000m *
                             item.Ingredient.PurchasePricePerKg;
            }

            lblCostPrice.Text = costPrice.ToString("0.00");
        }

        // Добавляет ингредиент в черновик рецепта.
        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            Ingredient ingredient =
                cmbIngredient.SelectedItem as Ingredient;

            if (ingredient == null)
            {
                MessageBox.Show("Выберите ингредиент.");
                return;
            }

            if (numQuantity.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля.");
                return;
            }

            RecipeItem existingItem = _draftRecipe.FirstOrDefault(
                item => item.Ingredient == ingredient);

            if (existingItem != null)
            {
                existingItem.QuantityGrams += numQuantity.Value;
            }
            else
            {
                _draftRecipe.Add(
                    new RecipeItem(
                        ingredient,
                        numQuantity.Value));
            }

            RefreshRecipe();
            cmbIngredient.SelectedIndex = -1;
            numQuantity.Value = numQuantity.Minimum;
        }

        // Удаляет выбранный ингредиент из черновика.
        private void btnRemoveIngredient_Click(object sender, EventArgs e)
        {
            if (dgvRecipe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите ингредиент в рецепте.");
                return;
            }

            RecipeItem item =
                dgvRecipe.SelectedRows[0].Tag as RecipeItem;

            if (item == null)
                return;

            _draftRecipe.Remove(item);

            RefreshRecipe();
        }

        // Фильтрует ингредиенты по введённому тексту.
        private void cmbIngredient_TextUpdate(object sender, EventArgs e)
        {
            string search = cmbIngredient.Text;

            var filtered = GlobalData.Ingredients
                .Where(item => item.Name.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            cmbIngredient.DataSource = filtered;
            cmbIngredient.DisplayMember = "Name";
            cmbIngredient.DroppedDown = true;

            cmbIngredient.SelectionStart = cmbIngredient.Text.Length;
            cmbIngredient.SelectionLength = 0;
        }

        // Сохраняет новое блюдо или изменения существующего.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название блюда.");
                txtName.Focus();
                return;
            }

            Category category = cmbCategory.SelectedItem as Category;

            if (category == null)
            {
                MessageBox.Show("Выберите категорию блюда.");
                return;
            }

            if (numPrice.Value < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной.");
                return;
            }

            if (_draftRecipe.Count == 0)
            {
                MessageBox.Show(
                    "Добавьте хотя бы один ингредиент в рецепт.");

                return;
            }

            string errorMessage;

            if (_isNew)
            {
                Dish createdDish;

                bool success = _menuController.TryAddDish(
                    txtName.Text,
                    category,
                    txtDescription.Text,
                    numPrice.Value.ToString(),
                    out createdDish,
                    out errorMessage);

                if (!success)
                {
                    MessageBox.Show(errorMessage);
                    return;
                }

                createdDish.RecipeItems = _draftRecipe
                    .Select(item => new RecipeItem(
                        item.Ingredient,
                        item.QuantityGrams))
                    .ToList();
            }
            else
            {
                bool success = _menuController.TryUpdateDish(
                    _originalDish,
                    txtName.Text,
                    category,
                    txtDescription.Text,
                    numPrice.Value.ToString(),
                    out errorMessage);

                if (!success)
                {
                    MessageBox.Show(errorMessage);
                    return;
                }

                _originalDish.RecipeItems = _draftRecipe
                    .Select(item => new RecipeItem(
                        item.Ingredient,
                        item.QuantityGrams))
                    .ToList();

                GlobalData.MenuPub.Notify(
                    "Рецепт блюда «" + _originalDish.Name +
                    "» изменён.");
            }

            GlobalData.SaveData();

            MessageBox.Show(
                "Блюдо успешно сохранено.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        // Закрывает форму без сохранения.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
