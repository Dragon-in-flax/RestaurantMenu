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
using RestaurantMenu.State;

namespace RestaurantMenu.Forms
{
    public partial class OrderCard : UserControl
    {
        private Order _order;
        private OrderItem _item;

        public event Action<OrderItem> StartCookingRequested;
        public event Action<OrderItem> MarkReadyRequested;

        public OrderCard()
        {
            InitializeComponent();
        }

        public OrderCard(Order order, OrderItem item)
            : this()
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _order = order;
            _item = item;

            DisplayItem();
        }

        private void DisplayItem()
        {
            lblOrderNumber.Text =
                "Заказ №" + _order.Id;

            lblOrderTime.Text =
                "Время: " + _order.CreatedAt.ToString("HH:mm");

            lblOrderStatus.Text = _item.StateName;

            rtbDishes.Text =
                _item.DishNameAtOrder +
                " × " + _item.Portions +
                "\nСумма: " + _item.TotalPrice.ToString("0.00") +
                " руб.";

            lblComment.Text = string.IsNullOrWhiteSpace(_item.Comment)
                ? "Нет"
                : _item.Comment;

            lblAllergies.Text = string.IsNullOrWhiteSpace(_item.Allergies)
                ? "Не указаны"
                : _item.Allergies;

            btnStartCooking.Enabled =
                _item.State is WaitingState;

            btnMarkReady.Enabled =
                _item.State is CookingState;
        }

        private void btnStartCooking_Click(object sender, EventArgs e)
        {
            if (_item == null)
                return;

            if (StartCookingRequested != null)
                StartCookingRequested(_item);
        }

        private void btnMarkReady_Click(object sender, EventArgs e)
        {
            if (_item == null)
                return;

            if (MarkReadyRequested != null)
                MarkReadyRequested(_item);
        }
    }
}
