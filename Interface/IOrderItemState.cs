using RestaurantMenu.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Interface
{
    public interface IOrderItemState
    {
        string Name { get; }

        bool CanEdit { get; }

        bool StartCooking(
            OrderItem item,
            out string errorMessage);

        bool MarkReady(
            OrderItem item,
            out string errorMessage);

        bool Cancel(
            OrderItem item,
            out string errorMessage);
    }
}
