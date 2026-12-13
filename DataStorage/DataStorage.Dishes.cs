using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    public static partial class DataStorage
    {
        private static void SaveDishes(JObject root)
        {
            JArray dishes = new JArray();

            foreach (Dish dish in GlobalData.Dishes)
            {
                int categoryId = dish.Category == null ? 0 : dish.Category.Id;
                JArray recipe = new JArray();

                foreach (RecipeItem recipeItem in dish.RecipeItems)
                {
                    if (recipeItem.Ingredient == null)
                        continue;

                    recipe.Add(new JObject
                    {
                        ["ingredientId"] = recipeItem.Ingredient.Id,
                        ["quantityGrams"] = DecimalText(recipeItem.QuantityGrams)
                    });
                }

                dishes.Add(new JObject
                {
                    ["name"] = dish.Name,
                    ["categoryId"] = categoryId,
                    ["composition"] = dish.Composition,
                    ["price"] = DecimalText(dish.Price),
                    ["isPublished"] = dish.IsPublished,
                    ["recipe"] = recipe
                });
            }

            root["dishes"] = dishes;
        }

        private static void LoadDishes(JObject root)
        {
            foreach (JToken item in GetArray(root, "dishes"))
            {
                int categoryId = ReadInt(item, "categoryId");
                Category category = GlobalData.Categories.Find(x => x.Id == categoryId);

                if (category == null)
                    continue;

                Dish dish = new Dish(
                    ReadString(item, "name"),
                    category,
                    ReadString(item, "composition"),
                    ReadDecimal(item, "price"));

                dish.IsPublished = ReadBool(item, "isPublished", true);

                foreach (JToken recipeItem in item["recipe"] as JArray ?? new JArray())
                {
                    int ingredientId = ReadInt(recipeItem, "ingredientId");
                    Ingredient ingredient = GlobalData.Ingredients.Find(
                        x => x.Id == ingredientId);

                    decimal quantity = ReadDecimal(recipeItem, "quantityGrams");

                    if (ingredient != null && quantity > 0)
                        dish.RecipeItems.Add(new RecipeItem(ingredient, quantity));
                }

                GlobalData.Dishes.Add(dish);
            }
        }
    }
}
