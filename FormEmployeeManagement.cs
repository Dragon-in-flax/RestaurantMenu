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
        //Состояние, чтобы поля не сбросились, пока выполняется код
        private bool _isUpdatingUI = false;
        public FormEmployeeManagement()
        {
            InitializeComponent();


            // Заполняет ComboBox ролей для найма
            //cmbRole.Items.Add("Официант");
            //cmbRole.Items.Add("Повар");

            LoadEmployeesToUI(); // Загружаем сотрудников при открытии
        }

        //Загрузка сотрудников в списки
        private void LoadEmployeesToUI()
        {
           /* _isUpdatingUI = true;

            // Очищает выпадающий список для просмотра истории
            cmbSelectEmployee.Items.Clear();

            // Добавляет имена всех сотрудников
            foreach (var emp in GlobalData.Employees)
            {
                cmbSelectEmployee.Items.Add(emp.Name);
            }

            //??? Очищает таблицу (если она есть) или просто обновляем ComboBox
            _isUpdatingUI = false;*/
        }


        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void dgvEmployees_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvEmployees_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {

        }

        private void btnExportHistory_Click(object sender, EventArgs e)
        {

        }
    }
}