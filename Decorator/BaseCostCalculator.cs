using RestaurantMenu.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Object
{
    public class BaseCostCalculator : ICostCalculator
    {
        public decimal Calculate(OrderItem item)
        {
            if (item == null)
                return 0;

            return item.UnitPriceAtOrder * item.Portions;
        }
    }
}
