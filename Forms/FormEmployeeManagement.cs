using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMenu
{
    public partial class FormEmployeeManagement : Form
    {
        private bool _isUpdatingUI;
        private Employee _selectedEmployee;

        private readonly List<string> _roles = new List<string>
        {
            "Официант",
            "Повар"
        };

        public FormEmployeeManagement()
        {
            InitializeComponent();

            ConfigureTable();
            LoadRoles();
            LoadEmployeesToUI();
        }

        // Настраивает таблицу сотрудников.
        private void ConfigureTable()
        {
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.MultiSelect = false;

            colEmployeeRole.DataSource = _roles;
        }

        // Заполняет список ролей.
        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(_roles.Cast<object>().ToArray());

            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        // Загружает сотрудников в таблицу.
        private void LoadEmployeesToUI()
        {
            _isUpdatingUI = true;

            dgvEmployees.Rows.Clear();

            for (int i = 0; i < GlobalData.Employees.Count; i++)
            {
                Employee employee = GlobalData.Employees[i];

                int rowIndex = dgvEmployees.Rows.Add(
                    i + 1,
                    employee.Name,
                    employee.Role,
                    employee.IsSubscribedToMenu,
                    employee.IsSubscribedToHR);

                dgvEmployees.Rows[rowIndex].Tag = employee;
            }

            _isUpdatingUI = false;

            ShowSelectedEmployeeHistory();
        }

        // Подключает или отключает подписку сотрудника.
        private void UpdateSubscriptions(Employee employee)
        {
            if (employee.IsSubscribedToMenu)
                GlobalData.MenuPub.Subscribe(employee);
            else
                GlobalData.MenuPub.Unsubscribe(employee);

            if (employee.IsSubscribedToHR)
                GlobalData.HrPub.Subscribe(employee);
            else
                GlobalData.HrPub.Unsubscribe(employee);
        }

        // Выбирает сотрудника из текущей строки.
        private Employee GetSelectedEmployee()
        {
            if (dgvEmployees.SelectedRows.Count == 0)
                return null;

            return dgvEmployees.SelectedRows[0].Tag as Employee;
        }

        // Показывает историю выбранного сотрудника.
        private void ShowSelectedEmployeeHistory()
        {
            _selectedEmployee = GetSelectedEmployee();

            rtbHistory.Clear();

            if (_selectedEmployee == null)
                return;

            foreach (string message in _selectedEmployee.GetHistory())
                rtbHistory.AppendText(message + Environment.NewLine);
        }

        // Добавляет нового сотрудника.
        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            string name = txtNameEmployee.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Введите имя сотрудника.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNameEmployee.Focus();
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите роль сотрудника.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (GlobalData.Employees.Any(existingEmployee =>
                    existingEmployee.Name.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    "Сотрудник с таким именем уже существует.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string role = cmbRole.SelectedItem.ToString();

            Employee employee = new Employee(name, role);

            GlobalData.Employees.Add(employee);

            UpdateSubscriptions(employee);

            GlobalData.HrPub.Notify(
                "Принят новый сотрудник: " + name +
                ". Должность: " + role + ".");

            GlobalData.SaveData();

            txtNameEmployee.Clear();

            LoadEmployeesToUI();

            MessageBox.Show(
                "Сотрудник успешно принят на работу.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Удаляет выбранного сотрудника.
        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            Employee employee = GetSelectedEmployee();

            if (employee == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Уволить сотрудника «" + employee.Name + "»?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            GlobalData.MenuPub.Unsubscribe(employee);
            GlobalData.HrPub.Unsubscribe(employee);

            GlobalData.Employees.Remove(employee);

            GlobalData.HrPub.Notify(
                "Сотрудник уволен: " + employee.Name + ".");

            GlobalData.SaveData();

            LoadEmployeesToUI();
        }

        // Отображает историю выбранного сотрудника.
        private void dgvEmployees_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (_isUpdatingUI)
                return;

            ShowSelectedEmployeeHistory();
        }

        // Обрабатывает изменение подписки или роли.
        private void dgvEmployees_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (_isUpdatingUI || e.RowIndex < 0)
                return;

            Employee employee =
                dgvEmployees.Rows[e.RowIndex].Tag as Employee;

            if (employee == null)
                return;

            DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

            if (e.ColumnIndex == colEmployeeRole.Index)
            {
                employee.Role =
                    Convert.ToString(row.Cells[colEmployeeRole.Index].Value);
            }

            if (e.ColumnIndex == colSubscribeMenu.Index)
            {
                employee.IsSubscribedToMenu =
                    Convert.ToBoolean(
                        row.Cells[colSubscribeMenu.Index].Value);

                UpdateSubscriptions(employee);
            }

            if (e.ColumnIndex == colSubscribeHR.Index)
            {
                employee.IsSubscribedToHR =
                    Convert.ToBoolean(
                        row.Cells[colSubscribeHR.Index].Value);

                UpdateSubscriptions(employee);
            }

            GlobalData.SaveData();
            ShowSelectedEmployeeHistory();
        }

        // Фиксирует изменение значения в таблице.
        private void dgvEmployees_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (dgvEmployees.IsCurrentCellDirty)
            {
                dgvEmployees.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        // Показывает историю всех сотрудников.
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            StringBuilder history = new StringBuilder();

            foreach (Employee employee in GlobalData.Employees)
            {
                history.AppendLine("Сотрудник: " + employee.Name);
                history.AppendLine("Роль: " + employee.Role);
                history.AppendLine("--------------------------------");

                foreach (string message in employee.GetHistory())
                    history.AppendLine(message);

                history.AppendLine();
            }

            rtbHistory.Text = history.ToString();
        }

        // Экспортирует историю выбранного сотрудника.
        private void btnExportHistory_Click(object sender, EventArgs e)
        {
            Employee employee = GetSelectedEmployee();

            if (employee == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter =
                    "Текстовый файл (*.txt)|*.txt|" +
                    "HTML-файл (*.html)|*.html|" +
                    "JSON-файл (*.json)|*.json";

                dialog.FileName = employee.Name + "_history";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                IExportStrategies_Subscriber strategy;

                string extension =
                    System.IO.Path.GetExtension(dialog.FileName)
                    .ToLowerInvariant();

                switch (extension)
                {
                    case ".html":
                        strategy = new HtmlExportStrategy();
                        break;

                    case ".json":
                        strategy = new JsonExportStrategy();
                        break;

                    default:
                        strategy = new TextExportStrategy();
                        break;
                }

                string content = strategy.Export(
                    employee.GetHistory(),
                    employee.Name);

                System.IO.File.WriteAllText(
                    dialog.FileName,
                    content,
                    Encoding.UTF8);

                MessageBox.Show(
                    "История успешно экспортирована.",
                    "Экспорт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}