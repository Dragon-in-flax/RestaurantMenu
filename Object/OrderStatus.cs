using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Object
{
    public enum OrderStatus
    {
        Waiting,
        Cooking,
        Ready,
        Cancelled,
        InProgress
    }
}
