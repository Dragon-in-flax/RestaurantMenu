using RestaurantMenu.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.Object
{
    public abstract class CostDecorator : ICostCalculator
    {
        protected readonly ICostCalculator Calculator;

        protected CostDecorator(ICostCalculator calculator)
        {
            if (calculator == null)
                throw new ArgumentNullException(nameof(calculator));

            Calculator = calculator;
        }

        public abstract decimal Calculate(OrderItem item);
    }
}
