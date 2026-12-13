using System.Linq;
using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    public static partial class DataStorage
    {
        private static void SaveCategories(JObject root)
        {
            JArray array = new JArray();

            foreach (Category category in GlobalData.Categories)
            {
                array.Add(new JObject
                {
                    ["id"] = category.Id,
                    ["name"] = category.Name,
                    ["description"] = category.Description
                });
            }

            root["categories"] = array;
        }

        private static void LoadCategories(JObject root)
        {
            foreach (JToken item in GetArray(root, "categories"))
            {
                int id = ReadInt(item, "id");
                string name = ReadString(item, "name");
                string description = ReadString(item, "description");

                if (id > 0 && !string.IsNullOrWhiteSpace(name))
                    GlobalData.Categories.Add(new Category(id, name, description));
            }

            if (GlobalData.Categories.Count == 0)
            {
                GlobalData.Categories.Add(new Category(1, "Горячие блюда", "Основные горячие блюда"));
                GlobalData.Categories.Add(new Category(2, "Салаты", "Холодные блюда и салаты"));
                GlobalData.Categories.Add(new Category(3, "Закуски", "Лёгкие закуски"));
                GlobalData.Categories.Add(new Category(4, "Десерты", "Сладкие блюда и выпечка"));
                GlobalData.Categories.Add(new Category(5, "Напитки", "Холодные и горячие напитки"));
            }
        }
    }
}
