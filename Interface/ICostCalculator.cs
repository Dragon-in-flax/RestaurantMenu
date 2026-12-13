using RestaurantMenu.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Interface
{
    public interface ICostCalculator
    {
        decimal Calculate(OrderItem item);
    }
}
