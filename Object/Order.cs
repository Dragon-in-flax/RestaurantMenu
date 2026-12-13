using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using RestaurantMenu.Interface;
using RestaurantMenu.State;

namespace RestaurantMenu.Object
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; private set; }

        public List<OrderItem> Items { get; private set; }

        public string Comment { get; set; }

        public decimal TotalPrice
        {
            get
            {
                return Items.Sum(item => item.TotalPrice);
            }
        }

        public OrderStatus Status
        {
            get
            {
                if (Items.Count == 0)
                    return OrderStatus.Waiting;

                if (Items.All(item =>
                    item.State is CancelledState))
                {
                    return OrderStatus.Cancelled;
                }

                List<OrderItem> activeItems = Items
                    .Where(item => !(item.State is CancelledState))
                    .ToList();

                if (activeItems.All(item =>
                    item.State is ReadyState))
                {
                    return OrderStatus.Ready;
                }

                if (activeItems.Any(item =>
                    item.State is CookingState))
                {
                    return OrderStatus.Cooking;
                }

                if (activeItems.Any(item =>
                    item.State is ReadyState))
                {
                    return OrderStatus.InProgress;
                }

                return OrderStatus.Waiting;
            }
        }

        public Order(int id)
        {
            Id = id;
            CreatedAt = DateTime.Now;
            Items = new List<OrderItem>();
            Comment = string.Empty;
        }

        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            Items.Add(item);
        }

        public bool RemoveItem(OrderItem item)
        {
            if (item == null)
                return false;

            if (!item.CanEdit)
                return false;

            return Items.Remove(item);
        }
    }
}
