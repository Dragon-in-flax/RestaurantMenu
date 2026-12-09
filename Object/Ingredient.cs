using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class Ingredient
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        //Закупочная цена за кг
        public decimal PurchasePricePerKg { get; set; }

        public Ingredient(int id, string name, decimal purchasePricePerKg)
        {
            Id = id;
            Name = name;
            PurchasePricePerKg = purchasePricePerKg;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
