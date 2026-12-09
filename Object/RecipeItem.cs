using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class RecipeItem
    {
        public Ingredient Ingredient { get; set; }
        //Количество ингредиентов в граммах
        public decimal QuantityGrams { get; set; }

        public RecipeItem(Ingredient ingredient, decimal quantityGrams)
        {
            Ingredient = ingredient;
            QuantityGrams = quantityGrams;
        }
    }
}
