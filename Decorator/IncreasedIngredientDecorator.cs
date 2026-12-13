using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Object
{
    public class IncreasedIngredientDecorator : CostDecorator
    {
        private readonly decimal _surcharge;

        public IncreasedIngredientDecorator(
            Interface.ICostCalculator calculator,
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
