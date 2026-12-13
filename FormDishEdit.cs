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
    public partial class FormDishEdit : Form
    {
        private Dish _dish;
        private MenuController _menuController;

        public FormDishEdit(Dish dish)
        {
            InitializeComponent();

            _dish = dish;
            _menuController = new MenuController();

            // Заполняет категории
            cmbCategory.DataSource = _menuController.GetAllCategories();
            cmbCategory.DisplayMember = "Name";

            // Загружает данные блюда
            txtName.Text = _dish.Name;
            cmbCategory.SelectedItem = _dish.Category;
            //txtComposition.Text = _dish.Composition;
            txtDescription.Text = _dish.Price.ToString();

            // Подключает обработчики
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            /*bool success = _menuController.TryUpdateDish(
                _dish,
                txtName.Text,
                cmbCategory.SelectedItem as Category,
                //txtComposition.Text,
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
            }*/

            /*MessageBox.Show(
                "Блюдо успешно изменено!",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);*/

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cmbIngredient_TextUpdate(object sender, EventArgs e)
        {

        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {

        }

        private void btnRemoveIngredient_Click(object sender, EventArgs e)
        {

        }
    }
}
