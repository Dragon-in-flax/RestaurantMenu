using RestaurantMenu.Decorator;
using RestaurantMenu.Interface;
using RestaurantMenu.Object;
using RestaurantMenu.State;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Controller
{
    public class OrderController
    {
        private static readonly List<Order> Orders =
            new List<Order>();

        private static int _nextItemId = 1;

        public OrderItem CreateOrderItem(Dish dish, int portions)
        {
            OrderItem item = new OrderItem(
                _nextItemId++,
                dish,
                portions);

            return item;
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return Orders.ToList();
        }

        public IEnumerable<Order> GetKitchenOrders()
        {
            return Orders
                .Where(order => order.Status != OrderStatus.Cancelled)
                .ToList();
        }

        public Order GetOrder(int id)
        {
            return Orders.FirstOrDefault(order => order.Id == id);
        }

        // Рассчитывает цену с учётом переданной доплаты.
        public decimal CalculateItemPrice(
            OrderItem item,
            Func<IngredientAdjustment, decimal> surchargeProvider)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            ICostCalculator calculator = new BaseCostCalculator();

            if (surchargeProvider == null)
                return calculator.Calculate(item);

            foreach (IngredientAdjustment adjustment
                in item.IngredientAdjustments)
            {
                if (adjustment.IsExcluded)
                    continue;

                decimal surcharge = surchargeProvider(adjustment);

                if (surcharge < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(surchargeProvider));

                if (adjustment.IsAdditional)
                {
                    calculator = new ExtraIngredientDecorator(
                        calculator,
                        surcharge);
                }
                else if (adjustment.Multiplier > 1m)
                {
                    calculator = new IncreasedIngredientDecorator(
                        calculator,
                        surcharge);
                }
            }

            return calculator.Calculate(item);
        }

        public void UpdateItemPrice(
            OrderItem item,
            Func<IngredientAdjustment, decimal> surchargeProvider)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (!item.CanEdit)
                throw new InvalidOperationException(
                    "Нельзя изменить стоимость позиции после начала приготовления.");

            decimal calculatedPrice = CalculateItemPrice(
                item,
                surchargeProvider);

            decimal basePrice =
                item.UnitPriceAtOrder * item.Portions;

            item.SetAdditionalCharge(calculatedPrice - basePrice);
        }

        // Создаёт заказ и резервирует все необходимые ингредиенты.
        public bool TryCreateOrder(
            List<OrderItem> items,
            out Order createdOrder,
            out string errorMessage)
        {
            createdOrder = null;
            errorMessage = null;

            if (items == null || items.Count == 0)
            {
                errorMessage = "Добавьте хотя бы одно блюдо в заказ.";
                return false;
            }

            Dictionary<OrderItem, List<OrderIngredientReservation>>
                reservationsByItem =
                    new Dictionary<OrderItem, List<OrderIngredientReservation>>();

            Dictionary<Ingredient, decimal> requiredQuantities =
                new Dictionary<Ingredient, decimal>();

            // Проверяет позиции и собирает необходимое количество ингредиентов.
            foreach (OrderItem item in items)
            {
                if (item == null || !(item.State is WaitingState))
                {
                    errorMessage =
                        "В заказе обнаружена недопустимая позиция.";
                    return false;
                }

                if (item.IsStockReserved)
                {
                    errorMessage =
                        "Для позиции уже зарезервирован склад.";
                    return false;
                }

                List<OrderIngredientReservation> itemReservations =
                    new List<OrderIngredientReservation>();

                foreach (IngredientAdjustment adjustment
                    in item.IngredientAdjustments)
                {
                    decimal quantity =
                        adjustment.GetFinalQuantity(item.Portions);

                    if (quantity <= 0)
                        continue;

                    Ingredient ingredient = adjustment.Ingredient;

                    if (!requiredQuantities.ContainsKey(ingredient))
                        requiredQuantities[ingredient] = 0;

                    requiredQuantities[ingredient] += quantity;

                    itemReservations.Add(
                        new OrderIngredientReservation(
                            ingredient,
                            quantity));
                }

                reservationsByItem[item] = itemReservations;
            }

            // Проверяет наличие всего необходимого до резервирования.
            foreach (KeyValuePair<Ingredient, decimal> requirement
                in requiredQuantities)
            {
                try
                {
                    StockBalance balance =
                        GlobalData.GetStockBalance(requirement.Key);

                    if (balance.AvailableQuantityGrams <
                        requirement.Value)
                    {
                        errorMessage =
                            "Недостаточно ингредиента: " +
                            requirement.Key.Name +
                            ". Требуется: " +
                            requirement.Value +
                            " г, доступно: " +
                            balance.AvailableQuantityGrams +
                            " г.";

                        return false;
                    }
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    return false;
                }
            }

            // Выполняет резервирование с возможностью отката.
            List<OrderIngredientReservation> appliedReservations =
                new List<OrderIngredientReservation>();

            try
            {
                foreach (List<OrderIngredientReservation> itemReservations
                    in reservationsByItem.Values)
                {
                    foreach (OrderIngredientReservation reservation
                        in itemReservations)
                    {
                        StockBalance balance =
                            GlobalData.GetStockBalance(
                                reservation.Ingredient);

                        balance.Reserve(reservation.QuantityGrams);
                        appliedReservations.Add(reservation);
                    }
                }
            }
            catch (Exception ex)
            {
                for (int i = appliedReservations.Count - 1; i >= 0; i--)
                {
                    OrderIngredientReservation reservation =
                        appliedReservations[i];

                    GlobalData.GetStockBalance(
                        reservation.Ingredient)
                        .ReleaseReservation(reservation.QuantityGrams);
                }

                errorMessage = ex.Message;
                return false;
            }

            // Закрепляет резерв за каждой позицией.
            foreach (KeyValuePair<OrderItem,
                List<OrderIngredientReservation>> entry
                in reservationsByItem)
            {
                entry.Key.SetReservations(entry.Value);
            }

            int nextOrderId = Orders.Count == 0
                ? 1
                : Orders.Max(existingOrder => existingOrder.Id) + 1;

            Order order = new Order(nextOrderId);

            foreach (OrderItem item in items)
                order.AddItem(item);

            Orders.Add(order);
            createdOrder = order;

            return true;
        }

        public bool TryStartCooking(
            OrderItem item,
            out string errorMessage)
        {
            errorMessage = null;

            if (item == null)
            {
                errorMessage = "Позиция заказа не найдена.";
                return false;
            }

            return item.StartCooking(out errorMessage);
        }

        // Списывает резерв после успешного приготовления.
        public bool TryMarkReady(
            OrderItem item,
            out string errorMessage)
        {
            errorMessage = null;

            if (item == null)
            {
                errorMessage = "Позиция заказа не найдена.";
                return false;
            }

            if (!(item.State is CookingState))
            {
                errorMessage =
                    "Позиция должна находиться в состоянии приготовления.";
                return false;
            }

            if (item.IsStockConsumed)
            {
                errorMessage = "Ингредиенты этой позиции уже списаны.";
                return false;
            }

            // Сначала проверяет наличие всех резервов.
            foreach (OrderIngredientReservation reservation
                in item.Reservations)
            {
                StockBalance balance =
                    GlobalData.GetStockBalance(reservation.Ingredient);

                if (balance.ReservedQuantityGrams <
                    reservation.QuantityGrams)
                {
                    errorMessage =
                        "Не найден полный резерв ингредиента: " +
                        reservation.Ingredient.Name;

                    return false;
                }
            }

            try
            {
                foreach (OrderIngredientReservation reservation
                    in item.Reservations)
                {
                    GlobalData.RegisterStockConsumption(
                        reservation.Ingredient,
                        reservation.QuantityGrams,
                        "Приготовление заказа");
                }

                item.MarkStockConsumed();

                return item.MarkReady(out errorMessage);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Отменяет позицию и освобождает её резерв.
        public bool TryCancelItem(
            OrderItem item,
            out string errorMessage)
        {
            errorMessage = null;

            if (item == null)
            {
                errorMessage = "Позиция заказа не найдена.";
                return false;
            }

            if (!(item.State is WaitingState))
            {
                errorMessage =
                    "Отменить можно только ожидающую позицию.";
                return false;
            }

            try
            {
                foreach (OrderIngredientReservation reservation
                    in item.Reservations)
                {
                    GlobalData.GetStockBalance(
                        reservation.Ingredient)
                        .ReleaseReservation(reservation.QuantityGrams);
                }

                item.ClearReservations();

                return item.Cancel(out errorMessage);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Отменяет заказ, только если все его позиции ещё ожидают.
        public bool TryCancelOrder(
            Order order,
            out string errorMessage)
        {
            errorMessage = null;

            if (order == null)
            {
                errorMessage = "Заказ не найден.";
                return false;
            }

            if (!order.CanCancel)
            {
                errorMessage =
                    "Нельзя отменить заказ: приготовление уже началось.";
                return false;
            }

            try
            {
                foreach (OrderItem item in order.Items)
                {
                    foreach (OrderIngredientReservation reservation
                        in item.Reservations)
                    {
                        GlobalData.GetStockBalance(
                            reservation.Ingredient)
                            .ReleaseReservation(
                                reservation.QuantityGrams);
                    }
                }

                foreach (OrderItem item in order.Items)
                {
                    item.ClearReservations();
                    item.Cancel(out errorMessage);
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
