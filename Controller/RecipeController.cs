using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Controller
{
    internal class RecipeController
    {
        public IEnumerable<RecipeItem> GetRecipeItems(Dish dish)
        {
            if (dish == null)
                return Enumerable.Empty<RecipeItem>();

            return dish.RecipeItems;
        }

        public IEnumerable<Ingredient> GetAllIngredients()
        {
            return GlobalData.Ingredients;
        }

        public bool TryAddOrUpdateRecipeItem(
            Dish dish,
            Ingredient ingredient,
            string quantityText,
            out string errorMessage)
        {
            errorMessage = null;

            if (dish == null || !GlobalData.Dishes.Contains(dish))
            {
                errorMessage = "Выберите существующее блюдо!";
                return false;
            }

            if (ingredient == null ||
                !GlobalData.Ingredients.Contains(ingredient))
            {
                errorMessage = "Выберите существующий ингредиент!";
                return false;
            }

            if (!decimal.TryParse(quantityText, out decimal quantity))
            {
                errorMessage = "Количество должно быть числом!";
                return false;
            }

            if (quantity <= 0)
            {
                errorMessage = "Количество должно быть больше нуля!";
                return false;
            }

            RecipeItem existingItem = dish.RecipeItems.FirstOrDefault(
                item => item.Ingredient == ingredient);

            if (existingItem != null)
            {
                existingItem.QuantityGrams = quantity;
            }
            else
            {
                dish.RecipeItems.Add(
                    new RecipeItem(ingredient, quantity));
            }

            return true;
        }

        public bool TryRemoveRecipeItem(
            Dish dish,
            RecipeItem item,
            out string errorMessage)
        {
            errorMessage = null;

            if (dish == null || !GlobalData.Dishes.Contains(dish))
            {
                errorMessage = "Блюдо не найдено!";
                return false;
            }

            if (item == null || !dish.RecipeItems.Contains(item))
            {
                errorMessage = "Выберите ингредиент рецепта!";
                return false;
            }

            dish.RecipeItems.Remove(item);

            return true;
        }

        public decimal GetCostPrice(Dish dish)
        {
            if (dish == null)
                return 0;

            return dish.CostPrice;
        }

        public bool HasRecipe(Dish dish)
        {
            return dish != null && dish.RecipeItems.Count > 0;
        }

        public bool IsRecipeValid(Dish dish, out string errorMessage)
        {
            errorMessage = null;

            if (dish == null || !GlobalData.Dishes.Contains(dish))
            {
                errorMessage = "Блюдо не найдено!";
                return false;
            }

            if (dish.RecipeItems.Count == 0)
            {
                errorMessage =
                    "В рецепте должен быть хотя бы один ингредиент!";
                return false;
            }

            foreach (RecipeItem item in dish.RecipeItems)
            {
                if (item.Ingredient == null)
                {
                    errorMessage =
                        "В рецепте обнаружен ингредиент без ссылки на объект!";
                    return false;
                }

                if (item.QuantityGrams <= 0)
                {
                    errorMessage =
                        "Количество ингредиента должно быть больше нуля!";
                    return false;
                }
            }

            return true;
        }
    }
}
