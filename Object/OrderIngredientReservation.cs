using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Object
{
    public class OrderIngredientReservation
    {
        public Ingredient Ingredient { get; private set; }

        public decimal QuantityGrams { get; private set; }

        public OrderIngredientReservation(
            Ingredient ingredient,
            decimal quantityGrams)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            if (quantityGrams <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(quantityGrams));

            Ingredient = ingredient;
            QuantityGrams = quantityGrams;
        }
    }
}
