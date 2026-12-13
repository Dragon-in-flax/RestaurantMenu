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
    public partial class FormOrderManagement : Form
    {
        private readonly OrderController _controller;

        public FormOrderManagement()
        {
            InitializeComponent();

            _controller = new OrderController();

            LoadStatusFilter();
            RefreshOrders();
        }

        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();

            cmbStatusFilter.Items.Add("Все состояния");
            cmbStatusFilter.Items.Add("Ожидает");
            cmbStatusFilter.Items.Add("Готовится");
            cmbStatusFilter.Items.Add("В процессе");
            cmbStatusFilter.Items.Add("Готов");
            cmbStatusFilter.Items.Add("Отменён");

            cmbStatusFilter.SelectedIndex = 0;
        }

        private string GetStatusText(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Waiting:
                    return "Ожидает";

                case OrderStatus.Cooking:
                    return "Готовится";

                case OrderStatus.InProgress:
                    return "В процессе";

                case OrderStatus.Ready:
                    return "Готов";

                case OrderStatus.Cancelled:
                    return "Отменён";

                default:
                    return "Неизвестно";
            }
        }

        private void RefreshOrders()
        {
            dgvOrders.Rows.Clear();

            string search = txtSearchOrder.Text.Trim();
            string statusFilter = cmbStatusFilter.SelectedItem == null
                ? "Все состояния"
                : cmbStatusFilter.SelectedItem.ToString();

            foreach (Order order in _controller.GetAllOrders())
            {
                string status = GetStatusText(order.Status);

                if (statusFilter != "Все состояния" &&
                    statusFilter != status)
                {
                    continue;
                }

                string itemsText = string.Join(
                    ", ",
                    order.Items.Select(item =>
                        item.DishNameAtOrder + " × " + item.Portions));

                if (!string.IsNullOrEmpty(search) &&
                    !order.Id.ToString().Contains(search) &&
                    itemsText.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                int rowIndex = dgvOrders.Rows.Add(
                    order.Id,
                    order.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    itemsText,
                    order.TotalPrice.ToString("0.00") + " руб.",
                    status);

                dgvOrders.Rows[rowIndex].Tag = order;
            }
        }

        private Order GetSelectedOrder()
        {
            if (dgvOrders.SelectedRows.Count == 0)
                return null;

            return dgvOrders.SelectedRows[0].Tag as Order;
        }

        private void txtSearchOrder_TextChanged(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void cmbStatusFilter_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            RefreshOrders();
        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            Order order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            string details = "Заказ №" + order.Id +
                "\nДата: " + order.CreatedAt.ToString("dd.MM.yyyy HH:mm") +
                "\nСостояние: " + GetStatusText(order.Status) +
                "\n\n";

            foreach (OrderItem item in order.Items)
            {
                details += item.DishNameAtOrder +
                    " × " + item.Portions +
                    " – " + item.StateName +
                    " – " + item.TotalPrice.ToString("0.00") +
                    " руб.\n";

                if (!string.IsNullOrWhiteSpace(item.Comment))
                    details += "Комментарий: " + item.Comment + "\n";

                if (!string.IsNullOrWhiteSpace(item.Allergies))
                    details += "Аллергии: " + item.Allergies + "\n";

                details += "\n";
            }

            details += "Итого: " +
                order.TotalPrice.ToString("0.00") + " руб.";

            MessageBox.Show(
                details,
                "Подробности заказа",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            Order order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Отменить заказ №" + order.Id + "?",
                "Подтверждение отмены",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            string errorMessage;

            if (!_controller.TryCancelOrder(order, out errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Отмена невозможна",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            RefreshOrders();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            RefreshOrders();
        }
    }
}
