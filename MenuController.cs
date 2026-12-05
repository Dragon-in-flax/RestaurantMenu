using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class MenuController
    {
        public bool TryAddDish( //Try сообщают об успехе через bool
            string name,
            Category category,
            string composition,
            string priceText,
            out Dish createdDish,
            out string errorMessage)
        {
            createdDish = null;
            errorMessage = null;

            // Проверяет название
            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Необходимо ввести название блюда!";
                return false;
            }

            // Проверяет категорию
            if (category == null)
            {
                errorMessage = "Выберите категорию блюда!";
                return false;
            }

            // Проверяет цену
            if (string.IsNullOrWhiteSpace(priceText))
            {
                errorMessage = "Необходимо ввести цену!";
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

            // Создаёт блюдо
            Dish newDish = new Dish(
                name.Trim(),
                category,
                composition.Trim(),
                price);

            // Добавляет блюдо в общее хранилище
            GlobalData.Dishes.Add(newDish);

            // Уведомляет подписчиков об изменении меню
            string notificationMessage =
                $"Добавлено новое блюдо: '{newDish.Name}' | " +
                $"Категория: {newDish.Category.Name} | " +
                $"Цена: {newDish.Price} руб.";

            GlobalData.MenuPub.Notify(notificationMessage);

            createdDish = newDish;

            return true;
        }
    }
}
