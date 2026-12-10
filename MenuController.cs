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


        public bool TryUpdateDish(
            Dish dish,
            string name,
            Category category,
            string composition,
            string priceText,
            out string errorMessage)
        {
            errorMessage = null;

            // Проверяет существование блюда
            if (dish == null || !GlobalData.Dishes.Contains(dish))
            {
                errorMessage = "Блюдо не найдено в меню!";
                return false;
            }

            // Проверяет название
            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Введите название блюда!";
                return false;
            }

            // Проверяет категорию
            if (category == null)
            {
                errorMessage = "Выберите категорию!";
                return false;
            }

            // Проверяет цену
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

            // Изменяет существующий объект
            dish.Name = name.Trim();
            dish.Category = category;
            dish.Composition = composition?.Trim() ?? "";
            dish.Price = price;

            // Уведомляет подписчиков
            GlobalData.MenuPub.Notify(
                $"Блюдо '{dish.Name}' изменено. Новая цена: {dish.Price} руб.");

            return true;
        }


        public bool TryDeleteDish(Dish dish, out string errorMessage)
        {
            errorMessage = null;

            if (dish == null)
            {
                errorMessage = "Выберите блюдо для удаления!";
                return false;
            }

            if (!GlobalData.Dishes.Contains(dish)) //проверяет, есть ли именно этот объект в коллекции
            {
                errorMessage = "Это блюдо не найдено в меню!";
                return false;
            }

            GlobalData.Dishes.Remove(dish);

            GlobalData.MenuPub.Notify(
                $"Блюдо '{dish.Name}' удалено из меню.");

            return true;
        }

        //Проверяет, есть ли блюда в меню
        public bool HasDishes()
        {
            return GlobalData.Dishes.Count > 0;
        }
        //Предоставляет категорию из выпадающего списка
        public IEnumerable<Category> GetAllCategories()
        {
            return GlobalData.Categories;
        }
        //Получать блюда определённой категории (будущий фильтр)
        public IEnumerable<Dish> GetDishesByCategory(Category category)
        {
            if (category == null)
                return GetAllDishes();

            return GlobalData.Dishes.Where(
                dish => dish.Category == category);
        }

        //IEnumerable позволяет перебирать коллекцию,
        //не предоставляя вызывающему коду интерфейс для добавления и удаления элементов.
        public IEnumerable<Dish> GetAllDishes()
        {
            return GlobalData.Dishes; //Загрузка данных
        }
    }
}
