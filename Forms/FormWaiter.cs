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
using RestaurantMenu.State;

namespace RestaurantMenu.Forms
{
    public partial class FormWaiter : Form
    {
        private readonly OrderController _controller;

        public FormWaiter()
        {
            InitializeComponent();

            _controller = new OrderController();

            UpdateCounters();
        }

        private void UpdateCounters()
        {
            var orders = _controller.GetAllOrders();

            int activeCount = orders.Count(order =>
                order.Status != OrderStatus.Ready &&
                order.Status != OrderStatus.Cancelled);

            int readyCount = orders.Count(order =>
                order.Status == OrderStatus.Ready);

            lblActiveOrders.Text =
                "Активные заказы: " + activeCount;

            lblReadyOrders.Text =
                "Готовые заказы: " + readyCount;
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            using (FormOrderCreate form = new FormOrderCreate())
            {
                form.ShowDialog();
            }

            UpdateCounters();
        }

        private void btnActiveOrders_Click(object sender, EventArgs e)
        {
            using (FormOrderManagement form = new FormOrderManagement())
            {
                form.ShowDialog();
            }

            UpdateCounters();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            using (FormWaiterMenu form = new FormWaiterMenu())
            {
                form.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdateCounters();
        }
    }
}
