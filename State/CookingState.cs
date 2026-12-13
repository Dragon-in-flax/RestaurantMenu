using RestaurantMenu.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace RestaurantMenu.State
{
    public class CookingState : OrderItemStateBase
    {
        public override string Name
        {
            get { return "Готовится"; }
        }

        public override bool CanEdit
        {
            get { return false; }
        }

        public override bool MarkReady(
            OrderItem item,
            out string errorMessage)
        {
            item.ChangeState(new ReadyState());

            errorMessage = null;
            return true;
        }
    }
}
