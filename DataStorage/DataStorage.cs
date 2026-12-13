using System;
using System.IO;
using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    // Управляет сохранением и загрузкой данных приложения.
    public static partial class DataStorage
    {
        private static readonly string DataFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "restaurant_data.json");

        public static void Save()
        {
            JObject root = new JObject();

            SaveCategories(root);
            SaveIngredients(root);
            SaveStock(root);
            SaveDishes(root);
            SaveEmployees(root);

            string temporaryPath = DataFilePath + ".tmp";
            File.WriteAllText(temporaryPath, root.ToString());

            if (File.Exists(DataFilePath))
                File.Replace(temporaryPath, DataFilePath, null);
            else
                File.Move(temporaryPath, DataFilePath);
        }

        public static void Load()
        {
            if (!File.Exists(DataFilePath))
                return;

            JObject root = JObject.Parse(File.ReadAllText(DataFilePath));

            GlobalData.Dishes.Clear();
            GlobalData.Employees.Clear();
            GlobalData.Ingredients.Clear();
            GlobalData.StockBalances.Clear();
            GlobalData.StockMovements.Clear();
            GlobalData.Categories.Clear();

            LoadCategories(root);
            LoadIngredients(root);
            LoadStock(root);
            LoadDishes(root);
            LoadEmployees(root);
        }
    }
}
