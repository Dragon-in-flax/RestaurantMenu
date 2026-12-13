using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using RestaurantMenu;

namespace RestaurantMenu
{
    public partial class FormMenuManagement : Form
    {
        private readonly MenuController _menuController;
        private readonly FormatterContext _formatterContext;

        private bool _isUpdating;

        public FormMenuManagement()
        {
            InitializeComponent();

            _menuController = new MenuController();
            _formatterContext = new FormatterContext();

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnClose.Click += btnClose_Click;

            ConfigureTable();
            LoadCategories();
            LoadFormats();

            RefreshDishList();
        }

        // Настраивает таблицу блюд.
        private void ConfigureTable()
        {
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.AllowUserToDeleteRows = false;
            dgvDishes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDishes.MultiSelect = false;

            colCategory.DataSource =
                _menuController.GetAllCategories().ToList();

            colCategory.DisplayMember = "Name";
            colCategory.ValueMember = "Id";

            colId.ReadOnly = true;
            colCostPrice.ReadOnly = true;
            colAvailable.ReadOnly = true;
        }

        // Загружает категории для фильтра.
        private void LoadCategories()
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("Все категории");

            foreach (Category category in
                _menuController.GetAllCategories())
            {
                cmbCategoryFilter.Items.Add(category);
            }

            cmbCategoryFilter.SelectedIndex = 0;
        }

        // Загружает форматы экспорта.
        private void LoadFormats()
        {
            cmbFormat.Items.Clear();

            cmbFormat.Items.Add("TXT");
            cmbFormat.Items.Add("HTML");
            cmbFormat.Items.Add("JSON");

            cmbFormat.SelectedIndex = 0;
        }

        // Проверяет наличие ингредиентов для блюда.
        private bool IsDishAvailable(Dish dish)
        {
            if (dish.RecipeItems.Count == 0)
                return false;

            foreach (RecipeItem item in dish.RecipeItems)
            {
                try
                {
                    StockBalance balance =
                        GlobalData.GetStockBalance(item.Ingredient);

                    if (balance.AvailableQuantityGrams <
                        item.QuantityGrams)
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }

            return true;
        }

        // Обновляет таблицу меню.
        private void RefreshDishList()
        {
            _isUpdating = true;

            dgvDishes.Rows.Clear();

            string search = txtSearch.Text.Trim();

            if (search == "Пусто")
                search = string.Empty;

            Category selectedCategory =
                cmbCategoryFilter.SelectedItem as Category;

            IEnumerable<Dish> dishes =
                _menuController.GetAllDishes();

            if (selectedCategory != null)
            {
                dishes = dishes.Where(dish =>
                    dish.Category == selectedCategory);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                dishes = dishes.Where(dish =>
                    dish.Name.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0);
            }

            foreach (Dish dish in dishes)
            {
                int rowIndex = dgvDishes.Rows.Add(
                    dgvDishes.Rows.Count + 1,
                    dish.Name,
                    dish.Category.Id,
                    dish.Price.ToString("0.00"),
                    dish.CostPrice.ToString("0.00"),
                    dish.IsPublished,
                    IsDishAvailable(dish));

                dgvDishes.Rows[rowIndex].Tag = dish;
            }

            _isUpdating = false;
        }

        // Возвращает выбранное блюдо.
        private Dish GetSelectedDish()
        {
            if (dgvDishes.SelectedRows.Count == 0)
                return null;

            return dgvDishes.SelectedRows[0].Tag as Dish;
        }

        // Открывает создание блюда.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (FormDishEdit form = new FormDishEdit())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    RefreshDishList();
            }
        }

        // Открывает редактирование блюда.
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Dish dish = GetSelectedDish();

            if (dish == null)
            {
                MessageBox.Show("Выберите блюдо.");
                return;
            }

            using (FormDishEdit form = new FormDishEdit(dish))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    RefreshDishList();
            }
        }

        // Удаляет выбранное блюдо.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Dish dish = GetSelectedDish();

            if (dish == null)
            {
                MessageBox.Show("Выберите блюдо.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить блюдо «" + dish.Name + "»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            string errorMessage;

            bool success = _menuController.TryDeleteDish(
                dish,
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage);
                return;
            }

            GlobalData.SaveData();
            RefreshDishList();
        }

        // Сохраняет изменение цены, категории или публикации.
        private void dgvDishes_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (_isUpdating || e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDishes.Rows[e.RowIndex];

            Dish dish = row.Tag as Dish;

            if (dish == null)
                return;

            string errorMessage = null;

            if (e.ColumnIndex == colPrice.Index)
            {
                string priceText =
                    Convert.ToString(row.Cells[colPrice.Index].Value);

                if (!decimal.TryParse(priceText, out decimal price) ||
                    price < 0)
                {
                    MessageBox.Show("Введите корректную цену.");
                    RefreshDishList();
                    return;
                }

                dish.Price = price;

                GlobalData.MenuPub.Notify(
                    "Изменена продажная цена блюда «" +
                    dish.Name + "»: " + price + " руб.");
            }

            if (e.ColumnIndex == colCategory.Index)
            {
                object value =
                    row.Cells[colCategory.Index].Value;

                if (value == null ||
                    !int.TryParse(value.ToString(), out int categoryId))
                {
                    RefreshDishList();
                    return;
                }

                Category category =
                    GlobalData.Categories.FirstOrDefault(
                        item => item.Id == categoryId);

                if (category == null)
                {
                    RefreshDishList();
                    return;
                }

                dish.Category = category;

                GlobalData.MenuPub.Notify(
                    "Изменена категория блюда «" +
                    dish.Name + "».");
            }

            if (e.ColumnIndex == colPublished.Index)
            {
                dish.IsPublished = Convert.ToBoolean(
                    row.Cells[colPublished.Index].Value);

                GlobalData.MenuPub.Notify(
                    dish.IsPublished
                    ? "Блюдо опубликовано: " + dish.Name
                    : "Публикация блюда снята: " + dish.Name);
            }

            GlobalData.SaveData();
            RefreshDishList();
        }

        // Фиксирует изменение значения в ячейке.
        private void dgvDishes_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (dgvDishes.IsCurrentCellDirty)
            {
                dgvDishes.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        // Обновляет поиск.
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshDishList();
        }

        // Применяет фильтр категории.
        private void cmbCategoryFilter_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            RefreshDishList();
        }

        // Выбирает стратегию и формирует меню.
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbFormat.SelectedItem == null)
                return;

            List<Dish> publishedDishes =
                _menuController.GetAllDishes()
                    .Where(dish => dish.IsPublished)
                    .ToList();

            if (publishedDishes.Count == 0)
            {
                MessageBox.Show("Нет опубликованных блюд.");
                return;
            }

            string format = cmbFormat.SelectedItem.ToString();

            switch (format)
            {
                case "HTML":
                    _formatterContext.SetStrategy(new HtmlStrategy());
                    break;

                case "JSON":
                    _formatterContext.SetStrategy(new JsonStrategy());
                    break;

                default:
                    _formatterContext.SetStrategy(new TextStrategy());
                    break;
            }

            txtOutput.Text =
                _formatterContext.ExecuteFormatting(publishedDishes);
        }

        // Сохраняет сформированное меню в файл.
        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOutput.Text))
            {
                MessageBox.Show("Сначала сформируйте меню.");
                return;
            }

            string format = cmbFormat.SelectedItem == null
                ? "TXT"
                : cmbFormat.SelectedItem.ToString();

            string extension = format == "HTML"
                ? ".html"
                : format == "JSON"
                    ? ".json"
                    : ".txt";

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter =
                    format + " файл (*" + extension + ")|*" + extension;

                dialog.FileName = "RestaurantMenu" + extension;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                File.WriteAllText(
                    dialog.FileName,
                    txtOutput.Text,
                    System.Text.Encoding.UTF8);

                MessageBox.Show("Меню сохранено.");
            }
        }

        // Закрывает форму.
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
