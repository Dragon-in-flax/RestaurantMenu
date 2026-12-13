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
    public partial class FormAdminOrders : Form
    {
        private readonly OrderController _controller;

        public FormAdminOrders()
        {
            InitializeComponent();

            _controller = new OrderController();

            if (txtSearch.Text == "Пусто")
                txtSearch.Clear();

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

            string search = txtSearch.Text.Trim();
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

                int quantity = order.Items.Sum(item => item.Portions);

                string comment = string.Join(
                    "; ",
                    order.Items
                        .Where(item => !string.IsNullOrWhiteSpace(item.Comment))
                        .Select(item => item.Comment));

                dgvOrders.Rows.Add(
                    order.Id,
                    order.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    itemsText,
                    quantity,
                    comment,
                    status);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void cmbStatusFilter_SelectedIndexChanged(
            object sender,
            EventArgs e)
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
