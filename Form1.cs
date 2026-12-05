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
        //Список блюд
        //private List<Dish> _dishes = new List<Dish>();
        //Переключатель стратегии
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

            cmbCategory.DataSource = GlobalData.Categories; //Источник данных для списка
            cmbCategory.DisplayMember = "Name"; //Указывает какое свойство объекта показывать пользователю
            cmbCategory.SelectedIndex = -1; //При запуске не выбрано категории
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (GlobalData.Dishes.Count == 0)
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
            string name = txtName.Text.Trim(); // Trim удаляет лишние пробелы в начале и конце текста
            //string category = txtCategory.Text.Trim();
            Category category= cmbCategory.SelectedItem as Category; //SelectedItem возвращает выбранный элемент списка
            if (category == null)
            {
                MessageBox.Show("Выдерите категорию блюда!");
                return;
            }
            string composition = txtComposition.Text.Trim();
            string priceText = txtPrice.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(priceText))
            {
                MessageBox.Show("Необходимо ввести название и цену!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом (например: 450,50)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Создает новое блюдо
            Dish newDish = new Dish(name, category, composition, price);
            GlobalData.Dishes.Add(newDish); // Добавляет в глобальный список

            //Отображение в реальном времени в ListBox
            lstDishes.Items.Add($"{name} – {price} руб.");

            //Очищает поля ввода
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtComposition.Clear();
            txtPrice.Clear();

            // ФОРМИРУЕТ СОБЫТИЕ И РАССЫЛАЕМ ЕГО!
            string notificationMessage = $"Добавлено новое блюдо: '{name}' | Категория: {category} | Цена: {price} руб.";

            GlobalData.MenuPub.Notify(notificationMessage);

            MessageBox.Show("Блюдо добавлено, уведомления разосланы подписчикам меню!");
        }

        private void btnOpenSubscribers_Click(object sender, EventArgs e)
        {
            //Создает вторую форму и передает туда Издателя и подписчиков
            Form2 form2 = new Form2();
            form2.ShowDialog(); //Блокирует Form1, пока открыта Form2

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GlobalData.LoadData();
            // Заполняет список на форме загруженными блюдами
            foreach (var d in GlobalData.Dishes)
                lstDishes.Items.Add($"{d.Name} - {d.Price} руб.");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            GlobalData.SaveData();
        }
    }
}
