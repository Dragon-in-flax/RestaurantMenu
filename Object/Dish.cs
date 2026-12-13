using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class Dish
    {
        public string Name { get; set; }

        public Category Category { get; set; }

        public string Composition { get; set; }

        // Продажная цена блюда.
        public decimal Price { get; set; }

        // Признак публикации блюда в меню.
        public bool IsPublished { get; set; }

        public List<RecipeItem> RecipeItems { get; set; }

        // Рассчитывает себестоимость по составу рецепта.
        public decimal CostPrice
        {
            get
            {
                decimal total = 0;

                foreach (RecipeItem item in RecipeItems)
                {
                    total += item.QuantityGrams / 1000m *
                             item.Ingredient.PurchasePricePerKg;
                }

                return total;
            }
        }

        public Dish(
            string name,
            Category category,
            string composition,
            decimal price)
        {
            Name = name;
            Category = category;
            Composition = composition;
            Price = price;

            IsPublished = true;

            RecipeItems = new List<RecipeItem>();
        }

        public override string ToString()
        {
            return Name + " – " + Price + " руб. (" +
                   Category.Name + ")";
        }
    }
}
