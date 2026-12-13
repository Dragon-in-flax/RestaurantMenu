using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    public static partial class DataStorage
    {
        private static void SaveIngredients(JObject root)
        {
            JArray array = new JArray();

            foreach (Ingredient ingredient in GlobalData.Ingredients)
            {
                array.Add(new JObject
                {
                    ["id"] = ingredient.Id,
                    ["name"] = ingredient.Name,
                    ["purchasePricePerKg"] = DecimalText(ingredient.PurchasePricePerKg)
                });
            }

            root["ingredients"] = array;
        }

        private static void LoadIngredients(JObject root)
        {
            foreach (JToken item in GetArray(root, "ingredients"))
            {
                int id = ReadInt(item, "id");
                string name = ReadString(item, "name");
                decimal price = ReadDecimal(item, "purchasePricePerKg");

                if (id <= 0 || string.IsNullOrWhiteSpace(name))
                    continue;

                GlobalData.Ingredients.Add(new Ingredient(id, name, price));
            }
        }
    }
}
