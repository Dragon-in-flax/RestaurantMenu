using RestaurantMenu.Interface;
using RestaurantMenu.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Decorator
{
    public class ExtraIngredientDecorator : CostDecorator
    {
        private readonly decimal _surcharge;

        public ExtraIngredientDecorator(
            ICostCalculator calculator,
            decimal surcharge)
            : base(calculator)
        {
            if (surcharge < 0)
                throw new ArgumentOutOfRangeException(nameof(surcharge));

            _surcharge = surcharge;
        }

        public override decimal Calculate(OrderItem item)
        {
            return Calculator.Calculate(item) + _surcharge;
        }
    }
}
