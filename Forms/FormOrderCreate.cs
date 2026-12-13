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
using RestaurantMenu.Object;

namespace RestaurantMenu.Forms
{
    public partial class FormOrderCreate : Form
    {
        private readonly OrderController _controller;

        private readonly List<OrderItem> _draftItems =
            new List<OrderItem>();

        private OrderItem _selectedItem;

        private bool _isUpdatingGrid;

        public FormOrderCreate()
        {
            InitializeComponent();

            _controller = new OrderController();

            ConfigureControls();
            LoadCategories();
            LoadDishes();
            RefreshCart();
        }

        private void ConfigureControls()
        {
            numPrice.DecimalPlaces = 0;
            numPrice.Increment = 1;
            numPrice.Minimum = 1;
            numPrice.Value = 1;

            dgvOrderIngredients.AllowUserToAddRows = false;
            dgvOrderIngredients.AllowUserToDeleteRows = false;
            dgvOrderIngredients.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrderIngredients.CurrentCellDirtyStateChanged +=
                dgvOrderIngredients_CurrentCellDirtyStateChanged;

            colIngredientMultiplier.Items.Clear();
            colIngredientMultiplier.Items.Add(0.5m);
            colIngredientMultiplier.Items.Add(1m);
            colIngredientMultiplier.Items.Add(1.5m);
            colIngredientMultiplier.Items.Add(2m);

            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrderItems.SelectionChanged += dgvOrderItems_SelectionChanged;
        }

        private void LoadCategories()
        {
            cmbDishCategory.Items.Clear();
            cmbDishCategory.Items.Add("Все категории");

            foreach (Category category in GlobalData.Categories)
                cmbDishCategory.Items.Add(category.Name);

            cmbDishCategory.SelectedIndex = 0;
        }

        private void LoadDishes()
        {
            flpDishes.Controls.Clear();

            string search = txtDishSearch.Text.Trim();

            foreach (Dish dish in GlobalData.Dishes)
            {
                if (!string.IsNullOrEmpty(search) &&
                    dish.Name.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                if (cmbDishCategory.SelectedIndex > 0 &&
                    dish.Category.Name != cmbDishCategory.SelectedItem.ToString())
                {
                    continue;
                }

                bool available = IsDishAvailable(dish, 1);

                DishCard card = new DishCard(dish, available);
                card.Width = flpDishes.ClientSize.Width - 25;
                card.AddRequested += AddDishToDraft;

                flpDishes.Controls.Add(card);
            }
        }

        private bool IsDishAvailable(Dish dish, int portions)
        {
            Dictionary<Ingredient, decimal> requirements =
                new Dictionary<Ingredient, decimal>();

            foreach (RecipeItem recipeItem in dish.RecipeItems)
            {
                if (!requirements.ContainsKey(recipeItem.Ingredient))
                    requirements[recipeItem.Ingredient] = 0;

                requirements[recipeItem.Ingredient] +=
                    recipeItem.QuantityGrams * portions;
            }

            foreach (KeyValuePair<Ingredient, decimal> requirement
                in requirements)
            {
                try
                {
                    StockBalance balance =
                        GlobalData.GetStockBalance(requirement.Key);

                    if (balance.AvailableQuantityGrams <
                        requirement.Value)
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }

            return true;
        }

        private void AddDishToDraft(Dish dish)
        {
            int portions = (int)numPrice.Value;

            if (!IsDishAvailable(dish, portions))
            {
                MessageBox.Show(
                    "Недостаточно ингредиентов для выбранного количества порций.",
                    "Недоступное блюдо",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            OrderItem item = _controller.CreateOrderItem(dish, portions);

            _draftItems.Add(item);
            _selectedItem = item;

            txtComment.Clear();
            txtAllergies.Clear();

            LoadSelectedItem();
            RefreshCart();
        }

        private void LoadSelectedItem()
        {
            dgvOrderIngredients.Rows.Clear();

            if (_selectedItem == null)
            {
                lblSelectedDishName.Text = "Блюдо не выбрано";
                return;
            }

            lblSelectedDishName.Text =
                _selectedItem.DishNameAtOrder;

            _isUpdatingGrid = true;

            foreach (IngredientAdjustment adjustment
                in _selectedItem.IngredientAdjustments)
            {
                int rowIndex = dgvOrderIngredients.Rows.Add(
                    adjustment.IngredientNameAtOrder,
                    adjustment.OriginalQuantityGrams,
                    adjustment.Multiplier,
                    adjustment.GetFinalQuantity(_selectedItem.Portions),
                    adjustment.IsExcluded);

                dgvOrderIngredients.Rows[rowIndex].Tag = adjustment;
            }

            numPrice.Value = _selectedItem.Portions;
            txtComment.Text = _selectedItem.Comment;
            txtAllergies.Text = _selectedItem.Allergies;

            _isUpdatingGrid = false;
        }

        private void UpdateSelectedItem()
        {
            if (_selectedItem == null || _isUpdatingGrid)
                return;

            if (!_selectedItem.CanEdit)
                return;

            foreach (DataGridViewRow row in dgvOrderIngredients.Rows)
            {
                IngredientAdjustment adjustment =
                    row.Tag as IngredientAdjustment;

                if (adjustment == null)
                    continue;

                decimal multiplier = Convert.ToDecimal(
                    row.Cells["colIngredientMultiplier"].Value);

                bool excluded = Convert.ToBoolean(
                    row.Cells["colExcludeIngredient"].Value);

                adjustment.Multiplier = multiplier;
                adjustment.IsExcluded = excluded;

                row.Cells["colFinalQuantity"].Value =
                    adjustment.GetFinalQuantity(_selectedItem.Portions);
            }

            _selectedItem.Comment = txtComment.Text;
            _selectedItem.Allergies = txtAllergies.Text;

            RefreshCart();
        }

        private void RefreshCart()
        {
            _isUpdatingGrid = true;

            dgvOrderItems.Rows.Clear();

            decimal total = 0;

            foreach (OrderItem item in _draftItems)
            {
                int rowIndex = dgvOrderItems.Rows.Add(
                    item.DishNameAtOrder,
                    item.Portions,
                    item.UnitPriceAtOrder.ToString("0.00"),
                    item.TotalPrice.ToString("0.00"));

                dgvOrderItems.Rows[rowIndex].Tag = item;

                if (item == _selectedItem)
                    dgvOrderItems.Rows[rowIndex].Selected = true;

                total += item.TotalPrice;
            }

            lblTotalPrice.Text = total.ToString("0.00") + " руб.";

            _isUpdatingGrid = false;
        }

        private OrderItem GetSelectedCartItem()
        {
            if (dgvOrderItems.SelectedRows.Count == 0)
                return null;

            return dgvOrderItems.SelectedRows[0].Tag as OrderItem;
        }

        private void txtDishSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDishes();
        }

        private void cmbDishCategory_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadDishes();
        }

        private void numPortions_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedItem == null || !_selectedItem.CanEdit)
                return;

            int portions = (int)numPrice.Value;

            if (!IsDishAvailableForAdjustments(_selectedItem, portions))
            {
                MessageBox.Show(
                    "На складе недостаточно ингредиентов для этого количества порций.",
                    "Недостаточно ингредиентов",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numPrice.Value = _selectedItem.Portions;
                return;
            }

            _selectedItem.SetPortions(portions);

            foreach (DataGridViewRow row in dgvOrderIngredients.Rows)
            {
                IngredientAdjustment adjustment =
                    row.Tag as IngredientAdjustment;

                if (adjustment != null)
                {
                    row.Cells["colFinalQuantity"].Value =
                        adjustment.GetFinalQuantity(portions);
                }
            }

            RefreshCart();
        }

        private bool IsDishAvailableForAdjustments(
            OrderItem item,
            int portions)
        {
            Dictionary<Ingredient, decimal> requirements =
                new Dictionary<Ingredient, decimal>();

            foreach (IngredientAdjustment adjustment
                in item.IngredientAdjustments)
            {
                decimal quantity = adjustment.IsExcluded
                    ? 0
                    : adjustment.OriginalQuantityGrams *
                      portions * adjustment.Multiplier;

                if (!requirements.ContainsKey(adjustment.Ingredient))
                    requirements[adjustment.Ingredient] = 0;

                requirements[adjustment.Ingredient] += quantity;
            }

            foreach (KeyValuePair<Ingredient, decimal> requirement
                in requirements)
            {
                try
                {
                    if (GlobalData.GetStockBalance(requirement.Key)
                        .AvailableQuantityGrams < requirement.Value)
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }

            return true;
        }

        private void dgvOrderItems_SelectionChanged(object sender, EventArgs e)
        {
            if (_isUpdatingGrid)
                return;

            OrderItem selectedItem = GetSelectedCartItem();

            if (selectedItem == null)
                return;

            _selectedItem = selectedItem;
            LoadSelectedItem();
        }

        private void dgvOrderIngredients_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _isUpdatingGrid)
                return;

            UpdateSelectedItem();
        }

        private void dgvOrderIngredients_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            DataGridView grid = sender as DataGridView;

            if (grid != null && grid.IsCurrentCellDirty)
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void btnRemoveOrderItem_Click(object sender, EventArgs e)
        {
            OrderItem item = GetSelectedCartItem();

            if (item == null)
                return;

            _draftItems.Remove(item);

            if (_selectedItem == item)
                _selectedItem = null;

            LoadSelectedItem();
            RefreshCart();
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            _draftItems.Clear();
            _selectedItem = null;

            LoadSelectedItem();
            RefreshCart();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (_draftItems.Count == 0)
            {
                MessageBox.Show(
                    "Добавьте хотя бы одно блюдо.",
                    "Пустой заказ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_selectedItem != null)
            {
                _selectedItem.Comment = txtComment.Text;
                _selectedItem.Allergies = txtAllergies.Text;
            }

            Order createdOrder;
            string errorMessage;

            bool success = _controller.TryCreateOrder(
                _draftItems,
                out createdOrder,
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Не удалось оформить заказ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                "Заказ №" + createdOrder.Id + " отправлен на кухню.",
                "Заказ оформлен",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _draftItems.Clear();
            _selectedItem = null;

            LoadSelectedItem();
            RefreshCart();
            LoadDishes();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }


    }
}
