using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMenu
{
    public partial class Form1 : Form
    {
        private MenuController _menuController = new MenuController();
        
        private FormatterContext _formatter = new FormatterContext();
        //Издатель (Наблюдаемый)
        //public MenuPublisher _publisher = new MenuPublisher();

        public Form1()
        {
            InitializeComponent();
            //Варианты выбора стратегии
            cmbFormat.Items.Add("Обычный текст");
            cmbFormat.Items.Add("HTML");
            cmbFormat.Items.Add("JSON");
            cmbFormat.SelectedIndex = 0; //Обычный теуст по умолчанию

            cmbCategory.DataSource = _menuController.GetAllCategories(); //Источник данных для списка
            cmbCategory.DisplayMember = "Name"; //Указывает какое свойство объекта показывать пользователю
            cmbCategory.SelectedIndex = -1; //При запуске не выбрано категории
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!_menuController.HasDishes())
            {
                MessageBox.Show("Сначала добавьте хотя бы одно блюдо!", "Список пуст");
                return;
            }

            // ВЫБОР ФОРМАТА FORMATTER
            if (cmbFormat.SelectedIndex == 0)
            {
                _formatter.SetStrategy(new TextStrategy());
            }
            else if (cmbFormat.SelectedIndex == 1)
            {
                _formatter.SetStrategy(new HtmlStrategy());
            }
            else if (cmbFormat.SelectedIndex == 2)
            {
                _formatter.SetStrategy(new JsonStrategy());
            }

            //Отправка данных в контекст стратегии
            string result = _formatter.ExecuteFormatting(GlobalData.Dishes);
            textBox.Text = result; //вывод
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Получает данные из полей формы
            string name = txtName.Text;
            Category category = cmbCategory.SelectedItem as Category;
            string composition = txtComposition.Text;
            string priceText = txtPrice.Text;

            // Передаёт данные контроллеру
            bool success = _menuController.TryAddDish(
                name,
                category,
                composition,
                priceText,
                out Dish newDish,
                out string errorMessage);

            // Если контроллер обнаружил ошибку
            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Отображает добавленное блюдо
            lstDishes.Items.Add(
                $"{newDish.Name} – {newDish.Price} руб.");

            // Очищает поля ввода
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtComposition.Clear();
            txtPrice.Clear();

            MessageBox.Show(
                "Блюдо добавлено, уведомления разосланы подписчикам меню!");
        }

        private void btnManageMenu_Click(object sender, EventArgs e)
        {
            using (FormMenuManagement form = new FormMenuManagement())
            {
                form.ShowDialog();
            }

            RefreshDishList();
        }

        private void btnOpenSubscribers_Click(object sender, EventArgs e)
        {
            //Создает вторую форму и передает туда Издателя и подписчиков
            FormEmployeeManagement form2 = new FormEmployeeManagement();
            form2.ShowDialog(); //Блокирует Form1, пока открыта Form2

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Загружает данные
            GlobalData.LoadData(); //пока остается для других данных

            // Получает блюда через контроллер
            RefreshDishList();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            GlobalData.SaveData();
        }

        private void RefreshDishList()
        {
            lstDishes.Items.Clear();

            foreach (Dish dish in _menuController.GetAllDishes())
            {
                lstDishes.Items.Add(
                    $"{dish.Name} – {dish.Price} руб.");
            }
        }

        private void btnManageIngredients_Click(object sender, EventArgs e)
        {
            using (FormIngredientManagement form = new FormIngredientManagement())
            {
                form.ShowDialog();
            }
        }

        private void btnManageRecipes_Click(object sender, EventArgs e)
        {
            using (FormRecipeManagement form =
        new FormRecipeManagement())
            {
                form.ShowDialog();
            }
        }
    }
}
