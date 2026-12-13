using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMenu.Forms
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        // Открывает управление меню.
        private void btnMenu_Click(object sender, EventArgs e)
        {
            using (FormMenuManagement form = new FormMenuManagement())
            {
                form.ShowDialog();
            }
        }

        // Открывает управление ингредиентами и складом.
        private void btnIngredients_Click(object sender, EventArgs e)
        {
            using (FormIngredientManagement form =
                new FormIngredientManagement())
            {
                form.ShowDialog();
            }
        }

        // Открывает управление сотрудниками.
        private void btnEmployees_Click(object sender, EventArgs e)
        {
            using (FormEmployeeManagement form =
                new FormEmployeeManagement())
            {
                form.ShowDialog();
            }
        }

        // Открывает просмотр заказов.
        private void btnOrders_Click(object sender, EventArgs e)
        {
            using (FormAdminOrders form = new FormAdminOrders())
            {
                form.ShowDialog();
            }
        }

        // Закрывает панель администратора.
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
