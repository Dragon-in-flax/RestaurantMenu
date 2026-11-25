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
    public partial class Form2 : Form
    {
        //Состояние, чтобы поля не сбросились, пока выполняется код
        private bool _isUpdatingUI = false;
        public Form2()
        {
            InitializeComponent();


            // Заполняет ComboBox ролей для найма
            cmbRole.Items.Add("Официант");
            cmbRole.Items.Add("Повар");

            LoadEmployeesToUI(); // Загружаем сотрудников при открытии
        }

        //Загрузка сотрудников в списки
        private void LoadEmployeesToUI()
        {
            _isUpdatingUI = true;

            // Очищает выпадающий список для просмотра истории
            cmbSelectEmployee.Items.Clear();

            // Добавляет имена всех сотрудников
            foreach (var emp in GlobalData.Employees)
            {
                cmbSelectEmployee.Items.Add(emp.Name);
            }

            //??? Очищает таблицу (если она есть) или просто обновляем ComboBox
            _isUpdatingUI = false;
        }

        //Фильтрация списка по группам
        private void chkGroup_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUI) return;

            _isUpdatingUI = true;
            cmbSelectEmployee.Items.Clear();

            bool showWaiters = chkWaiter.Checked; // Галочка "Официанты"
            bool showChefs = chkChef.Checked;     // Галочка "Повара"

            // Если ни одна не выбрана, показывает всех
            if (!showWaiters && !showChefs)
            {
                foreach (var emp in GlobalData.Employees)
                    cmbSelectEmployee.Items.Add(emp.Name);
            }
            else
            {
                foreach (var emp in GlobalData.Employees)
                {
                    if (showWaiters && emp.Role == "Официант")
                        cmbSelectEmployee.Items.Add(emp.Name);
                    if (showChefs && emp.Role == "Повар")
                        cmbSelectEmployee.Items.Add(emp.Name);
                }
            }
            _isUpdatingUI = false;
        }

        //Автозаполнение полей при выборе сотрудника
        private void cmbSelectEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUI || cmbSelectEmployee.SelectedIndex == -1) return;

            string selectedName = cmbSelectEmployee.SelectedItem.ToString();
            Employee emp = GlobalData.Employees.Find(x => x.Name == selectedName);

            if (emp != null)
            {
                _isUpdatingUI = true;

                txtName.Text = emp.Name;
                cmbRole.SelectedItem = emp.Role;

                // Показывает, подписан ли он на кадры и меню. 
                chkSubHR.Checked = emp.IsSubscribedToHR;
                chkSubMenu.Checked = emp.IsSubscribedToMenu;

                // Показываем историю сотрудника
                rtbHistory.Clear();
                foreach (var msg in emp.GetHistory())
                    rtbHistory.AppendText(msg + "\n\n"); // Добавляем пустую строку для отступа

                _isUpdatingUI = false;
            }
        }

        //Найм сотрудника
        private void btnHire_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name) || cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Введите имя и выберите роль!");
                return;
            }

            // Проверка на дубликат
            if (GlobalData.Employees.Exists(x => x.Name == name))
            {
                MessageBox.Show("Сотрудник с таким именем уже работает!");
                return;
            }

            // Создает нового сотрудника
            Employee newEmp = new Employee(name, cmbRole.SelectedItem.ToString());

            //Читает подписки при найме
            newEmp.IsSubscribedToMenu = chkSubMenu.Checked;
            newEmp.IsSubscribedToHR = chkSubHR.Checked;
            //Подписывает нового сотрудника
            if (newEmp.IsSubscribedToMenu) GlobalData.MenuPub.Subscribe(newEmp);
            if (newEmp.IsSubscribedToHR) GlobalData.HrPub.Subscribe(newEmp);

            GlobalData.Employees.Add(newEmp);

            // Отправляем кадровое уведомление всем, кто подписан на отдел кадров
            string hrMessage = $"В наш коллектив принят новый сотрудник: {newEmp.Name} (Должность: {newEmp.Role}).";
            GlobalData.HrPub.Notify(hrMessage);

            MessageBox.Show($"Сотрудник {name} успешно нанят!");

            // Очищает поля после найма
            txtName.Clear();
            cmbRole.SelectedIndex = -1;
            chkSubHR.Checked = false;
            chkSubMenu.Checked = false;

            LoadEmployeesToUI(); // Обновляет список
        }

        //Увольнение сотрудника
        private void btnFire_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            Employee emp = GlobalData.Employees.Find(x => x.Name == name);
            if (emp != null)
            {
                // Отписывает от всех уведомлений!
                GlobalData.MenuPub.Unsubscribe(emp);
                GlobalData.HrPub.Unsubscribe(emp);

                // Удаляет из списка
                GlobalData.Employees.Remove(emp);

                //Уведомление об увольнении
                string hrMessage = $"Сотрудник {emp.Name} (Должность: {emp.Role}) покинул наш коллектив.";
                GlobalData.HrPub.Notify(hrMessage);

                MessageBox.Show($"Сотрудник {name} уволен!");

                // Очищает поля
                txtName.Clear();
                cmbRole.SelectedIndex = -1;
                chkSubHR.Checked = false;
                chkSubMenu.Checked = false;
                //lstHistory.Items.Clear();
                rtbHistory.Clear();

                LoadEmployeesToUI(); // Обновляет список
            }
            else
            {
                MessageBox.Show("Сотрудник не найден!");
            }
        }

        //Подпись на уведомления
        private void chkSubMenu_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUI) return;
            string name = txtName.Text.Trim();
            Employee emp = GlobalData.Employees.Find(x => x.Name == name);

            if (emp != null)
            {
                emp.IsSubscribedToMenu = chkSubMenu.Checked;
                if (chkSubMenu.Checked) GlobalData.MenuPub.Subscribe(emp);
                else GlobalData.MenuPub.Unsubscribe(emp);
            }
        }
        //Подпись на уведомления
        private void chkSubHR_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUI) return;
            string name = txtName.Text.Trim();
            Employee emp = GlobalData.Employees.Find(x => x.Name == name);

            if (emp != null)
            {
                emp.IsSubscribedToHR = chkSubHR.Checked;
                if (chkSubHR.Checked) GlobalData.HrPub.Subscribe(emp);
                else GlobalData.HrPub.Unsubscribe(emp);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (cmbSelectEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника для экспорта его истории!");
                return;
            }

            string name = cmbSelectEmployee.SelectedItem.ToString();
            Employee emp = GlobalData.Employees.Find(x => x.Name == name);

            if (emp.GetHistory().Count == 0)
            {
                MessageBox.Show("У этого сотрудника пока нет уведомлений!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            // Вот тут задает доступные форматы!
            sfd.Filter = "HTML-документ (*.html)|*.html|Текстовый файл (*.txt)|*.txt|JSON-файл (*.json)|*.json";
            sfd.FileName = $"history_{emp.Name}";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                IExportStrategies_Subscriber strategy = null;

                // Определяем, какой формат выбрал пользователь
                if (sfd.FilterIndex == 1) // Первый в списке - HTML
                    strategy = new HtmlExportStrategy();
                else if (sfd.FilterIndex == 2) // Второй - TXT
                    strategy = new TextExportStrategy();
                else if (sfd.FilterIndex == 3) // Третий - JSON
                    strategy = new JsonExportStrategy();

                string fileContent = strategy.Export(emp.GetHistory(), emp.Name);
                System.IO.File.WriteAllText(sfd.FileName, fileContent);

                MessageBox.Show("Экспорт успешно завершен!");
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            rtbHistory.Clear(); // Очищаем поле

            // Если ничего не выбрано - показываем ВСЕ уведомления всех сотрудников
            if (!chkWaiter.Checked && !chkChef.Checked)
            {
                rtbHistory.AppendText(" ОБЩИЙ ЖУРНАЛ ВСЕХ СОТРУДНИКОВ \n\n");
                foreach (var emp in GlobalData.Employees)
                {
                    foreach (var msg in emp.GetHistory())
                        rtbHistory.AppendText(msg + "\n");
                }
            }
            else
            {
                // Если выбраны группы - фильтруем
                rtbHistory.AppendText(" ЖУРНАЛ ВЫБРАННЫХ ГРУПП \n\n");
                foreach (var emp in GlobalData.Employees)
                {
                    if ((chkWaiter.Checked && emp.Role == "Официант") ||
                        (chkChef.Checked && emp.Role == "Повар"))
                    {
                        foreach (var msg in emp.GetHistory())
                            rtbHistory.AppendText(msg + "\n");
                    }

                }
            }
        }
    }
}