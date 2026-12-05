using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    // Тип складской операции
    public enum StockMovementType
    {
        Receipt,    // Поступление
        Consumption, // Расход на приготовление
        WriteOff    // Списание
    }
    public class StockMovement
    {
        public int Id { get; private set; }
        public Ingredient Ingredient { get; private set; }
        // Количество в граммах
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
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            if (quantityGrams <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(quantityGrams),
                    "Количество должно быть больше нуля.");

            Id = id;
            Ingredient = ingredient;
            QuantityGrams = quantityGrams;
            Type = type;
            Description = description;
            Date = DateTime.Now; //Устанавливает текущую дату
        }
    }
}
