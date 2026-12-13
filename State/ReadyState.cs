using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu.State
{
    public class ReadyState : OrderItemStateBase
    {
        public override string Name
        {
            get { return "Готово"; }
        }

        public override bool CanEdit
        {
            get { return false; }
        }
    }
}
