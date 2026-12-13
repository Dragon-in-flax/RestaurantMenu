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
    // Хранит общие коллекции и предоставляет операции предметной области.
    public class GlobalData
    {
        public static List<Dish> Dishes = new List<Dish>();
        public static List<Employee> Employees = new List<Employee>();
        public static List<Ingredient> Ingredients = new List<Ingredient>();
        public static List<StockBalance> StockBalances = new List<StockBalance>();
        public static List<StockMovement> StockMovements = new List<StockMovement>();

        public static List<Category> Categories = new List<Category>
        {
            new Category(1, "Горячие блюда", "Основные горячие блюда"),
            new Category(2, "Салаты", "Холодные блюда и салаты"),
            new Category(3, "Закуски", "Лёгкие закуски"),
            new Category(4, "Десерты", "Сладкие блюда и выпечка"),
            new Category(5, "Напитки", "Холодные и горячие напитки")
        };

        public static MenuPublisher MenuPub = new MenuPublisher();
        public static HRPublisher HrPub = new HRPublisher();

        public static StockBalance GetStockBalance(Ingredient ingredient)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            StockBalance balance = StockBalances.Find(x => x.Ingredient == ingredient);
            if (balance == null)
                throw new InvalidOperationException("Для этого ингредиента не найден складской остаток.");

            return balance;
        }

        public static void RegisterIngredient(string name, decimal purchasePricePerKg)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Укажите название ингредиента.");

            if (purchasePricePerKg < 0)
                throw new ArgumentOutOfRangeException(nameof(purchasePricePerKg));

            if (Ingredients.Exists(x => x.Name.Equals(
                name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ингредиент с таким названием уже существует.");

            int nextId = Ingredients.Count == 0 ? 1 : Ingredients.Max(x => x.Id) + 1;
            Ingredient ingredient = new Ingredient(nextId, name.Trim(), purchasePricePerKg);

            Ingredients.Add(ingredient);
            StockBalances.Add(new StockBalance(ingredient));
        }

        public static void RegisterStockReceipt(
            Ingredient ingredient, decimal quantityGrams, string description)
        {
            StockBalance balance = GetStockBalance(ingredient);
            balance.AddStock(quantityGrams);
            StockMovements.Add(new StockMovement(
                GetNextStockMovementId(), ingredient, quantityGrams,
                StockMovementType.Receipt, description));
        }

        public static void RegisterStockWriteOff(
            Ingredient ingredient, decimal quantityGrams, string description)
        {
            StockBalance balance = GetStockBalance(ingredient);
            balance.WriteOff(quantityGrams);
            StockMovements.Add(new StockMovement(
                GetNextStockMovementId(), ingredient, quantityGrams,
                StockMovementType.WriteOff, description));
        }

        public static void RegisterStockConsumption(
            Ingredient ingredient, decimal quantityGrams, string description)
        {
            StockBalance balance = GetStockBalance(ingredient);
            balance.ConsumeReserved(quantityGrams);
            StockMovements.Add(new StockMovement(
                GetNextStockMovementId(), ingredient, quantityGrams,
                StockMovementType.Consumption, description));
        }

        private static int GetNextStockMovementId()
        {
            return StockMovements.Count == 0 ? 1 : StockMovements.Max(x => x.Id) + 1;
        }

        public static void SaveData()
        {
            DataStorage.Save();
        }

        public static void LoadData()
        {
            DataStorage.Load();
        }
    }
}
