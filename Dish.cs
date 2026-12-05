using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class Dish
    {
        public string Name {  get; set; }
        public Category Category { get; set; }
        public string Composition { get; set; }
        public decimal Price { get; set; }

        public List<RecipeItem> RecipeItems { get; set; } //Список ингредиентов в рецепте

        public Dish(string name, Category category, string composition, decimal price)
        {
            Name = name;
            Category = category;
            Composition = composition;
            Price = price;
            //Пустой список ингредиентов рецепта при создании блюда
            RecipeItems = new List<RecipeItem>();
        }
    }
}
