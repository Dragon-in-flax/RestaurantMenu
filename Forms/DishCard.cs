using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantMenu.Object;
using RestaurantMenu;

namespace RestaurantMenu.Forms
{
    public partial class DishCard : UserControl
    {
        private Dish _dish;

        public event Action<Dish> AddRequested;

        // Создаёт пустую карточку.
        public DishCard()
        {
            InitializeComponent();
        }

        // Создаёт карточку с выбранным блюдом.
        public DishCard(Dish dish, bool isAvailable)
            : this()
        {
            SetDish(dish, isAvailable);
        }

        // Заполняет карточку данными блюда.
        public void SetDish(Dish dish, bool isAvailable)
        {
            if (dish == null)
                throw new ArgumentNullException(nameof(dish));

            _dish = dish;

            lblDishName.Text = dish.Name;

            lblDishComposition.Text =
                string.IsNullOrWhiteSpace(dish.Composition)
                ? "Состав не указан"
                : dish.Composition;

            lblDishPrice.Text =
                dish.Price.ToString("0.00") + " руб.";

            lblDishAvailability.Text = isAvailable
                ? "Доступно"
                : "Недостаточно ингредиентов";

            btnAddDish.Enabled = isAvailable;
        }

        // Передаёт выбранное блюдо форме создания заказа.
        private void btnAddDish_Click(object sender, EventArgs e)
        {
            if (_dish == null)
                return;

            AddRequested?.Invoke(_dish);
        }
    }
}
