using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public enum StockMovementType
    {
        Receipt,
        Consumption,
        WriteOff
    }

    public class StockMovement
    {
        public int Id { get; private set; }
        public Ingredient Ingredient { get; private set; }
        public decimal QuantityGrams { get; private set; }
        public DateTime Date { get; private set; }
        public string Description { get; private set; }
        public StockMovementType Type { get; private set; }

        public StockMovement(
            int id,
            Ingredient ingredient,
            decimal quantityGrams,
            StockMovementType type,
            string description)
            : this(id, ingredient, quantityGrams, type, description, DateTime.Now)
        {
        }

        public StockMovement(
            int id,
            Ingredient ingredient,
            decimal quantityGrams,
            StockMovementType type,
            string description,
            DateTime date)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));
            if (quantityGrams <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantityGrams));

            Id = id;
            Ingredient = ingredient;
            QuantityGrams = quantityGrams;
            Type = type;
            Description = description;
            Date = date;
        }
    }
}
