using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class JsonStrategy : IFormatStrategy
    {
        public string Format(List<Dish> dishes)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("["); //Начало массива JSON

            for (int i = 0; i < dishes.Count; i++)
            {
                var dish = dishes[i];

                //Экранирование символов
                string safeName = EscapeJson(dish.Name);
                string safeCategory = EscapeJson(dish.Category.Name);
                string safeComposition = EscapeJson(dish.Composition);

                sb.AppendLine("  {");
                sb.AppendLine($"    \"name\": \"{safeName}\","); 
                sb.AppendLine($"    \"category\": \"{safeCategory}\",");
                sb.AppendLine($"    \"composition\": \"{safeComposition}\",");
                string priceStr = dish.Price.ToString(System.Globalization.CultureInfo.InvariantCulture);
                sb.AppendLine($"    \"price\": {priceStr}");

                //Запятая если не последнее блюдо
                if (i < dishes.Count - 1) sb.AppendLine("  },");
                else sb.AppendLine("  }");
            }

            sb.AppendLine("]"); //Конец массива

            return sb.ToString();
        }

        private string EscapeJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
        }
    }
}
