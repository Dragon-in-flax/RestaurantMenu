using RestaurantMenu.Interface;
using RestaurantMenu.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public abstract class OrderItemStateBase : IOrderItemState
    {
        public abstract string Name { get; }

        public abstract bool CanEdit { get; }

        public virtual bool StartCooking(
            OrderItem item,
            out string errorMessage)
        {
            errorMessage = "Нельзя начать приготовление в текущем состоянии.";
            return false;
        }

        public virtual bool MarkReady(
            OrderItem item,
            out string errorMessage)
        {
            errorMessage = "Нельзя отметить позицию готовой в текущем состоянии.";
            return false;
        }

        public virtual bool Cancel(
            OrderItem item,
            out string errorMessage)
        {
            errorMessage = "Нельзя отменить позицию в текущем состоянии.";
            return false;
        }
    }
}
