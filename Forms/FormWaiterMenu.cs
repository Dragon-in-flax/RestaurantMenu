using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantMenu;

namespace RestaurantMenu.Forms
{
    public partial class FormWaiterMenu : Form
    {
        public FormWaiterMenu()
        {
            InitializeComponent();

            LoadCategories();
            RefreshDishes();
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Все категории");

            foreach (Category category in GlobalData.Categories)
                cmbCategory.Items.Add(category.Name);

            cmbCategory.SelectedIndex = 0;
        }

        private bool IsAvailable(Dish dish)
        {
            foreach (RecipeItem recipeItem in dish.RecipeItems)
            {
                try
                {
                    StockBalance balance =
                        GlobalData.GetStockBalance(recipeItem.Ingredient);

                    if (balance.AvailableQuantityGrams <
                        recipeItem.QuantityGrams)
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

        private void RefreshDishes()
        {
            dgvStock.Rows.Clear();

            string search = txtSearch.Text.Trim();

            foreach (Dish dish in GlobalData.Dishes)
            {
                if (!string.IsNullOrEmpty(search) &&
                    dish.Name.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                if (cmbCategory.SelectedIndex > 0 &&
                    dish.Category.Name != cmbCategory.SelectedItem.ToString())
                {
                    continue;
                }

                bool available = IsAvailable(dish);

                dgvStock.Rows.Add(
                    dish.Name,
                    dish.Category.Name,
                    dish.Composition,
                    dish.Price.ToString("0.00") + " руб.",
                    available);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshDishes();
        }

        private void cmbCategory_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            RefreshDishes();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
