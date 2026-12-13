using RestaurantMenu.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RestaurantMenu.State
{
    public class WaitingState : OrderItemStateBase
    {
        public override string Name
        {
            get { return "Ожидает приготовления"; }
        }

        public override bool CanEdit
        {
            get { return true; }
        }

        public override bool StartCooking(
            OrderItem item,
            out string errorMessage)
        {
            item.ChangeState(new CookingState());

            errorMessage = null;
            return true;
        }

        public override bool Cancel(
            OrderItem item,
            out string errorMessage)
        {
            item.ChangeState(new CancelledState());

            errorMessage = null;
            return true;
        }
    }
}
