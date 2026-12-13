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
    public partial class FormKitchen : Form
    {
        private readonly OrderController _controller;

        public FormKitchen()
        {
            InitializeComponent();

            _controller = new OrderController();

            RefreshKitchen();
        }

        public void RefreshKitchen()
        {
            flpWaiting.Controls.Clear();
            flpCooking.Controls.Clear();
            flpReady.Controls.Clear();

            foreach (Order order in _controller.GetKitchenOrders())
            {
                foreach (OrderItem item in order.Items)
                {
                    if (item.State is CancelledState)
                        continue;

                    OrderCard card = new OrderCard(order, item);

                    card.Width = flpWaiting.ClientSize.Width - 25;
                    card.Margin = new Padding(5);

                    card.StartCookingRequested += StartCooking;
                    card.MarkReadyRequested += MarkReady;

                    if (item.State is WaitingState)
                    {
                        card.BackColor = Color.Moccasin;
                        flpWaiting.Controls.Add(card);
                    }
                    else if (item.State is CookingState)
                    {
                        card.BackColor = Color.LightBlue;
                        flpCooking.Controls.Add(card);
                    }
                    else if (item.State is ReadyState)
                    {
                        card.BackColor = Color.LightGreen;
                        flpReady.Controls.Add(card);
                    }
                }
            }
        }

        private void StartCooking(OrderItem item)
        {
            string errorMessage;

            if (!_controller.TryStartCooking(item, out errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Не удалось начать приготовление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshKitchen();
        }

        private void MarkReady(OrderItem item)
        {
            string errorMessage;

            if (!_controller.TryMarkReady(item, out errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Не удалось завершить приготовление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshKitchen();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
