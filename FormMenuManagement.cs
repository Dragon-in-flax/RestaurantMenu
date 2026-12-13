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
    public partial class FormMenuManagement : Form
    {
        private MenuController _menuController = new MenuController();
        public FormMenuManagement()
        {
            InitializeComponent();

            btnDelete.Click += btnDelete_Click;
            btnClose.Click += btnClose_Click;
            btnEdit.Click += btnEdit_Click;

            RefreshDishList();

        }

        private void RefreshDishList()
        {
            /*lstDishes.Items.Clear();

            foreach (Dish dish in _menuController.GetAllDishes())
            {
                lstDishes.Items.Add(dish);
            }*/
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            /*Dish selectedDish = lstDishes.SelectedItem as Dish;

            if (selectedDish == null)
            {
                MessageBox.Show("Выберите блюдо для удаления!");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить блюдо «{selectedDish.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            bool success = _menuController.TryDeleteDish(
                selectedDish,
                out string errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage);
                RefreshDishList();
                return;
            }

            RefreshDishList();

            MessageBox.Show("Блюдо удалено!");*/
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Получает выбранное блюдо
           /* Dish selectedDish = lstDishes.SelectedItem as Dish;

            if (selectedDish == null)
            {
                MessageBox.Show("Выберите блюдо для редактирования!");
                return;
            }

            // Открывает форму редактирования
            using (FormDishEdit form = new FormDishEdit(selectedDish))
            {
                DialogResult result = form.ShowDialog();

                // Если изменения сохранены
                if (result == DialogResult.OK)
                {
                    RefreshDishList();
                }
            }*/
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {

        }

        private void dgvDishes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDishes_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }
    }
}
