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

        public decimal OriginalQuantityGrams { get; private set; }

        public bool IsAdditional { get; private set; }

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

        public IngredientAdjustment(
            Ingredient ingredient,
            decimal originalQuantityGrams)
            : this(ingredient, originalQuantityGrams, false)
        {
        }

        public IngredientAdjustment(
            Ingredient ingredient,
            decimal originalQuantityGrams,
            bool isAdditional)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            if (originalQuantityGrams < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(originalQuantityGrams));

            Ingredient = ingredient;
            IngredientNameAtOrder = ingredient.Name;
            OriginalQuantityGrams = originalQuantityGrams;
            IsAdditional = isAdditional;

            Multiplier = 1m;
            IsExcluded = false;
        }

        public decimal GetFinalQuantity(int portions)
        {
            if (portions <= 0)
                throw new ArgumentOutOfRangeException(nameof(portions));

            if (IsExcluded)
                return 0;

            return OriginalQuantityGrams * portions * Multiplier;
        }
    }
}
