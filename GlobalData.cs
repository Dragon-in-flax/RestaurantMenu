using System;
using System.Collections.Generic;
using System.IO; //Работа с файлами
using System.Windows.Forms;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{   //Хранилище данных
    public class GlobalData
    {
        public static List<Dish> Dishes = new List<Dish>();
        public static List<Employee> Employees = new List<Employee>();

        // Ингредиенты
        public static List<Ingredient> Ingredients = new List<Ingredient>();
        // Остатки ингредиентов на складе
        public static List<StockBalance> StockBalances = new List<StockBalance>();
        // История складских операций
        public static List<StockMovement> StockMovements = new List<StockMovement>();

        public static List<Category> Categories = new List<Category>
        {
            new Category(1, "Горячие блюда", "Основные горячие блюда"),
            new Category(2, "Салаты", "Холодные блюда и салаты"),
            new Category(3, "Закуски", "Лёгкие закуски"),
            new Category(4, "Десерты", "Сладкие блюда и выпечка"),
            new Category(5, "Напитки", "Холодные и горячие напитки")
        };

        //Издатели (Наблюдаемые)
        public static MenuPublisher MenuPub = new MenuPublisher();
        public static HRPublisher HrPub = new HRPublisher();

        //Ищет складской остаток ингредиента
        public static StockBalance GetStockBalance(Ingredient ingredient)
        {
            if (ingredient == null)
                throw new System.ArgumentNullException(nameof(ingredient));

            foreach (StockBalance balance in StockBalances)
            {
                if (balance.Ingredient == ingredient)
                    return balance;
            }

            throw new System.InvalidOperationException(
                "Для этого ингредиента не найден складской остаток.");
        }

        //Одновременное добавление ингредиента в Ингредиенты и добавление на склад, как возможная пзиция
        public static void RegisterIngredient(
            string name,
            decimal purchasePricePerKg)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Укажите название ингредиента.");

            if (purchasePricePerKg < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(purchasePricePerKg),
                    "Закупочная цена не может быть отрицательной.");

            // Проверяет, существует ли ингредиент с таким названием
            foreach (Ingredient ingredient in Ingredients)
            {
                if (ingredient.Name.Equals(
                    name.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Ингредиент с таким названием уже существует.");
                }
            }

            // Определяет следующий идентификатор
            int nextId = 1;

            foreach (Ingredient ingredient in Ingredients)
            {
                if (ingredient.Id >= nextId)
                    nextId = ingredient.Id + 1;
            }

            // Создаёт ингредиент
            Ingredient newIngredient = new Ingredient(
                nextId,
                name.Trim(),
                purchasePricePerKg);

            // Добавляет ингредиент и создаём для него складской остаток
            Ingredients.Add(newIngredient);
            StockBalances.Add(new StockBalance(newIngredient));
        }

        //Поступление ингредиента на склад
        public static void RegisterStockReceipt(
            Ingredient ingredient,
            decimal quantityGrams,
            string description)
        {
            StockBalance balance = GetStockBalance(ingredient);

            balance.AddStock(quantityGrams);

            StockMovement movement = new StockMovement(
                GetNextStockMovementId(),
                ingredient,
                quantityGrams,
                StockMovementType.Receipt,
                description);

            StockMovements.Add(movement);
        }

        //Списание
        public static void RegisterStockWriteOff(
            Ingredient ingredient,
            decimal quantityGrams,
            string description)
        {
            StockBalance balance = GetStockBalance(ingredient);

            balance.WriteOff(quantityGrams);

            StockMovement movement = new StockMovement(
                GetNextStockMovementId(),
                ingredient,
                quantityGrams,
                StockMovementType.WriteOff,
                description);

            StockMovements.Add(movement);
        }

        //Регистрация расхода
        public static void RegisterStockConsumption(
            Ingredient ingredient,
            decimal quantityGrams,
            string description)
        {
            StockBalance balance = GetStockBalance(ingredient);

            balance.ConsumeReserved(quantityGrams);

            StockMovement movement = new StockMovement(
                GetNextStockMovementId(),
                ingredient,
                quantityGrams,
                StockMovementType.Consumption,
                description);

            StockMovements.Add(movement);
        }

        //Генерация идентификаторов операций
        private static int GetNextStockMovementId()
        {
            int maxId = 0;

            foreach (StockMovement movement in StockMovements)
            {
                if (movement.Id > maxId)
                    maxId = movement.Id;
            }

            return maxId + 1;
        }

        private static string _menuFile = Path.Combine(Application.StartupPath, "menu_data.txt");
        private static string _employeesFile = Path.Combine(Application.StartupPath, "employees_data.txt");

        //СОХРАНЕНИЕ
        public static void SaveData()
        {
            // Сохраняет меню (Название;Категория;Состав;Цена)
            List<string> menuLines = new List<string>();
            foreach (var d in Dishes) menuLines.Add($"{d.Name};{d.Category};{d.Composition};{d.Price}");
            File.WriteAllLines(_menuFile, menuLines);

            // Сохраняет сотрудников (Имя;Роль;ПодписанНаМеню;ПодписанНаКадры)
            List<string> empLines = new List<string>();
            foreach (var e in Employees)
            {
                string historyStr = string.Join("||", e.History);
                empLines.Add($"{e.Name};{e.Role};{e.IsSubscribedToMenu};{e.IsSubscribedToHR};{historyStr}");
            }

            File.WriteAllLines(_employeesFile, empLines);
        }

        //ЗАГРУЗКА
        public static void LoadData()
        {
            Dishes.Clear();
            Employees.Clear();
            MenuPub = new MenuPublisher(); // Очищаем издателей при загрузке
            HrPub = new HRPublisher();

            // Загружает меню
            if (File.Exists(_menuFile))
            {
                string[] lines = File.ReadAllLines(_menuFile);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(';');
                    if (parts.Length == 4)
                    {
                        //Dishes.Add(new Dish(parts[0], parts[1], parts[2], decimal.Parse(parts[3])));
                        Category category = Categories.Find(c => c.Name == parts[1]);
                        if (category == null)
                        {
                            int nextId = Categories.Count > 0
                                ? Categories.Max(c => c.Id) + 1 : 1;
                            category = new Category(nextId, parts[1], "Импортировано из старого меню");
                            Categories.Add(category);
                        }

                        Dishes.Add(new Dish(parts[0], category, parts[2], decimal.Parse(parts[3])));
                    }
                }
            }

            // Загружает сотрудников
            if (File.Exists(_employeesFile))
            {
                //Запустить, чтобы очистить сотрудников
                //File.WriteAllText(_employeesFile, string.Empty);
                string[] lines = File.ReadAllLines(_employeesFile);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue; // Пропускаем пустые строки
                    string[] parts = line.Split(';');
                    if (parts.Length >= 4)
                    {
                        try // Добавляем try-catch на случай битых данных
                        {
                            Employee emp = new Employee(parts[0], parts[1]);
                            emp.IsSubscribedToMenu = bool.Parse(parts[2]);
                            emp.IsSubscribedToHR = bool.Parse(parts[3]);

                            if (parts.Length == 5 && !string.IsNullOrEmpty(parts[4]))
                            {
                                emp.History.AddRange(parts[4].Split(new string[] { "||" }, StringSplitOptions.None));
                            }
                            Employees.Add(emp);
                            if (emp.IsSubscribedToMenu) MenuPub.Subscribe(emp);
                            if (emp.IsSubscribedToHR) HrPub.Subscribe(emp);
                        }
                        catch { /* Если строка битая - пропускаем её */ }
                    }
                }
            }
        }
    }
}
