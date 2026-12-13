using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class StockBalance
    {
        public Ingredient Ingredient { get; private set; }
        //Физическое количество ингредиента на складе
        public decimal OnHandQuantityGrams { get; private set; }
        //Количество зарезервированное под заказы
        public decimal ReservedQuantityGrams { get; private set; }
        //Количество доступное для новых заказов
        public decimal AvailableQuantityGrams
        {
            get { return OnHandQuantityGrams - ReservedQuantityGrams; }
        }
        public StockBalance(Ingredient ingredient)
        {
            if (ingredient == null)
            {
                throw new ArgumentNullException(nameof(ingredient));
            }

            Ingredient = ingredient;
            OnHandQuantityGrams = 0;
            ReservedQuantityGrams = 0;
        }

        // Восстанавливает остаток и резерв из файла сохранения.
        public void RestoreState(decimal onHand, decimal reserved)
        {
            if (onHand < 0 || reserved < 0 || reserved > onHand)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(onHand),
                    "Складские значения некорректны.");
            }

            OnHandQuantityGrams = onHand;
            ReservedQuantityGrams = reserved;
        }

        //Поступление продукта на склад
        public void AddStock(decimal quantityGrams)
        {
            CheckPositiveQuantity(quantityGrams);
            OnHandQuantityGrams += quantityGrams;
        }

        //Резервирование продукта под заказ
        public void Reserve(decimal quantityGrams)
        {
            CheckPositiveQuantity(quantityGrams);

            if (quantityGrams > AvailableQuantityGrams)
                throw new System.InvalidOperationException(
                    "Недостаточно свободного количества ингредиента на складе.");

            ReservedQuantityGrams += quantityGrams;
        }

        //Отмена резерва
        public void ReleaseReservation(decimal quantityGrams)
        {
            CheckPositiveQuantity(quantityGrams);

            if (quantityGrams > ReservedQuantityGrams)
                throw new System.InvalidOperationException(
                    "Нельзя освободить больше зарезервированного количества.");

            ReservedQuantityGrams -= quantityGrams;
        }

        //Перевод зарезервированного продукта в расход
        public void ConsumeReserved(decimal quantityGrams)
        {
            CheckPositiveQuantity(quantityGrams);

            if (quantityGrams > ReservedQuantityGrams)
                throw new System.InvalidOperationException(
                    "Недостаточно зарезервированного количества.");

            ReservedQuantityGrams -= quantityGrams;
            OnHandQuantityGrams -= quantityGrams;
        }

        //Списание продукта, не находящегося в резерве
        public void WriteOff(decimal quantityGrams)
        {
            CheckPositiveQuantity(quantityGrams);

            if (quantityGrams > AvailableQuantityGrams)
                throw new System.InvalidOperationException(
                    "Нельзя списать зарезервированный продукт.");

            OnHandQuantityGrams -= quantityGrams;
        }

        private void CheckPositiveQuantity(decimal quantityGrams)
        {
            if (quantityGrams <= 0)
                throw new System.ArgumentOutOfRangeException(
                    nameof(quantityGrams),
                    "Количество должно быть больше нуля.");
        }
    }
}
