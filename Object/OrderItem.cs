using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantMenu.Interface;
using RestaurantMenu.State;

namespace RestaurantMenu.Object
{
    public class OrderItem
    {
        public int Id { get; set; }

        public Dish Dish { get; private set; }

        public string DishNameAtOrder { get; private set; }

        public int Portions { get; private set; }

        public decimal UnitPriceAtOrder { get; private set; }

        public decimal TotalPrice
        {
            get { return UnitPriceAtOrder * Portions; }
        }

        public List<IngredientAdjustment> IngredientAdjustments { get; private set; }

        public string Comment { get; set; }

        public string Allergies { get; set; }

        public IOrderItemState State { get; private set; }

        public string StateName
        {
            get { return State.Name; }
        }

        public bool CanEdit
        {
            get { return State.CanEdit; }
        }

        public OrderItem(int id, Dish dish, int portions)
        {
            if (dish == null)
                throw new ArgumentNullException(nameof(dish));

            if (portions <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(portions),
                    "Количество порций должно быть больше нуля.");

            Id = id;
            Dish = dish;
            DishNameAtOrder = dish.Name;
            Portions = portions;
            UnitPriceAtOrder = dish.Price;

            Comment = string.Empty;
            Allergies = string.Empty;

            IngredientAdjustments =
                new List<IngredientAdjustment>();

            // Создаёт отдельную настройку для каждого ингредиента рецепта.
            foreach (RecipeItem recipeItem in dish.RecipeItems)
            {
                IngredientAdjustments.Add(
                    new IngredientAdjustment(
                        recipeItem.Ingredient,
                        recipeItem.QuantityGrams));
            }

            State = new WaitingState();
        }

        public void SetPortions(int portions)
        {
            if (!CanEdit)
                throw new InvalidOperationException(
                    "Нельзя изменить позицию после начала приготовления.");

            if (portions <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(portions),
                    "Количество порций должно быть больше нуля.");

            Portions = portions;
        }

        public bool StartCooking(out string errorMessage)
        {
            return State.StartCooking(this, out errorMessage);
        }

        public bool MarkReady(out string errorMessage)
        {
            return State.MarkReady(this, out errorMessage);
        }

        public bool Cancel(out string errorMessage)
        {
            return State.Cancel(this, out errorMessage);
        }

        internal void ChangeState(IOrderItemState newState)
        {
            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            State = newState;
        }
    }
}
