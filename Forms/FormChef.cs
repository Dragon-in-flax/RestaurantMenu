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
    public partial class FormChef : Form
    {
        private readonly OrderController _controller;

        public FormChef()
        {
            InitializeComponent();

            _controller = new OrderController();

            UpdateCounters();
        }

        private void UpdateCounters()
        {
            var orders = _controller.GetAllOrders();

            int waitingCount = orders.Count(order =>
                order.Items.Any(item => item.State is WaitingState));

            int cookingCount = orders.Count(order =>
                order.Items.Any(item => item.State is CookingState));

            lblWaitingOrders.Text = waitingCount.ToString();
            lblCookingOrders.Text = cookingCount.ToString();
        }

        private void btnOpenKitchen_Click(object sender, EventArgs e)
        {
            using (FormKitchen kitchen = new FormKitchen())
            {
                kitchen.ShowDialog();
            }

            UpdateCounters();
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
