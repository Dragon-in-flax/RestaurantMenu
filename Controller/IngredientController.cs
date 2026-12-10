using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Controller
{
    public class IngredientController
    {
        // Возвращает список всех ингредиентов
        public IEnumerable<Ingredient> GetAllIngredients()
        {
            return GlobalData.Ingredients;
        }

        // Возвращает складские остатки
        public IEnumerable<StockBalance> GetAllStockBalances()
        {
            return GlobalData.StockBalances;
        }

        // Возвращает историю складских операций
        public IEnumerable<StockMovement> GetAllStockMovements()
        {
            return GlobalData.StockMovements;
        }

        // Добавляет новый ингредиент
        public bool TryAddIngredient(
            string name,
            string priceText,
            out Ingredient createdIngredient,
            out string errorMessage)
        {
            createdIngredient = null;
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Введите название ингредиента!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(priceText))
            {
                errorMessage = "Введите закупочную цену!";
                return false;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                errorMessage = "Цена должна быть числом!";
                return false;
            }

            if (price < 0)
            {
                errorMessage = "Цена не может быть отрицательной!";
                return false;
            }

            try
            {
                GlobalData.RegisterIngredient(name, price);

                // Находим только что добавленный ингредиент
                foreach (Ingredient ingredient in GlobalData.Ingredients)
                {
                    if (ingredient.Name.Equals(
                        name.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        createdIngredient = ingredient;
                        break;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Изменяет название и закупочную цену ингредиента
        public bool TryUpdateIngredient(
            Ingredient ingredient,
            string name,
            string priceText,
            out string errorMessage)
        {
            errorMessage = null;

            if (ingredient == null ||
                !GlobalData.Ingredients.Contains(ingredient))
            {
                errorMessage = "Ингредиент не найден!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Введите название ингредиента!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(priceText) ||
                !decimal.TryParse(priceText, out decimal price))
            {
                errorMessage = "Введите корректную закупочную цену!";
                return false;
            }

            if (price < 0)
            {
                errorMessage = "Цена не может быть отрицательной!";
                return false;
            }

            // Проверяем, нет ли другого ингредиента с таким названием
            foreach (Ingredient existing in GlobalData.Ingredients)
            {
                if (existing != ingredient &&
                    existing.Name.Equals(
                        name.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Ингредиент с таким названием уже существует!";
                    return false;
                }
            }

            // Изменяем существующий объект
            ingredient.Name = name.Trim();
            ingredient.PurchasePricePerKg = price;

            return true;
        }

        // Регистрирует поступление ингредиента на склад
        public bool TryRegisterReceipt(
            Ingredient ingredient,
            string quantityText,
            string description,
            out string errorMessage)
        {
            errorMessage = null;

            if (!IsIngredientRegistered(ingredient))
            {
                errorMessage = "Выберите существующий ингредиент!";
                return false;
            }

            if (!TryParseQuantity(quantityText, out decimal quantity))
            {
                errorMessage = "Введите корректное количество в граммах!";
                return false;
            }

            try
            {
                GlobalData.RegisterStockReceipt(
                    ingredient,
                    quantity,
                    description);

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Регистрирует списание ингредиента со склада
        public bool TryRegisterWriteOff(
            Ingredient ingredient,
            string quantityText,
            string description,
            out string errorMessage)
        {
            errorMessage = null;

            if (!IsIngredientRegistered(ingredient))
            {
                errorMessage = "Выберите существующий ингредиент!";
                return false;
            }

            if (!TryParseQuantity(quantityText, out decimal quantity))
            {
                errorMessage = "Введите корректное количество в граммах!";
                return false;
            }

            try
            {
                GlobalData.RegisterStockWriteOff(
                    ingredient,
                    quantity,
                    description);

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Проверяет, зарегистрирован ли ингредиент
        private bool IsIngredientRegistered(Ingredient ingredient)
        {
            return ingredient != null &&
                   GlobalData.Ingredients.Contains(ingredient);
        }

        // Проверяет введённое количество
        private bool TryParseQuantity(
            string quantityText,
            out decimal quantity)
        {
            quantity = 0;

            if (!decimal.TryParse(quantityText, out quantity))
                return false;

            return quantity > 0;
        }
    }
}
