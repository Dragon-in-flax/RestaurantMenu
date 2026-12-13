using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Object
{
    public class IngredientAdjustment
    {
        public Ingredient Ingredient { get; private set; }

        public string IngredientNameAtOrder { get; private set; }

        // Исходное количество ингредиента на одну порцию.
        public decimal OriginalQuantityGrams { get; private set; }

        private decimal _multiplier;

        public decimal Multiplier
        {
            get { return _multiplier; }
            set
            {
                if (value != 0.5m && value != 1m &&
                    value != 1.5m && value != 2m)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        "Допустимые множители: 0.5, 1, 1.5 и 2.");
                }

                _multiplier = value;
            }
        }

        public bool IsExcluded { get; set; }

        public decimal GetFinalQuantity(int portions)
        {
            if (portions <= 0)
                throw new ArgumentOutOfRangeException(nameof(portions));

            if (IsExcluded)
                return 0;

            return OriginalQuantityGrams * portions * Multiplier;
        }

        public IngredientAdjustment(
            Ingredient ingredient,
            decimal originalQuantityGrams)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            if (originalQuantityGrams < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(originalQuantityGrams));

            Ingredient = ingredient;
            IngredientNameAtOrder = ingredient.Name;
            OriginalQuantityGrams = originalQuantityGrams;
            Multiplier = 1m;
            IsExcluded = false;
        }
    }
}
