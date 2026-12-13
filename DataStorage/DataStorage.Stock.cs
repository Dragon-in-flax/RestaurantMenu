using System;
using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    public static partial class DataStorage
    {
        private static void SaveStock(JObject root)
        {
            JArray balances = new JArray();

            foreach (StockBalance balance in GlobalData.StockBalances)
            {
                balances.Add(new JObject
                {
                    ["ingredientId"] = balance.Ingredient.Id,
                    ["onHand"] = DecimalText(balance.OnHandQuantityGrams),
                    ["reserved"] = DecimalText(balance.ReservedQuantityGrams)
                });
            }

            JArray movements = new JArray();

            foreach (StockMovement movement in GlobalData.StockMovements)
            {
                movements.Add(new JObject
                {
                    ["id"] = movement.Id,
                    ["ingredientId"] = movement.Ingredient.Id,
                    ["quantity"] = DecimalText(movement.QuantityGrams),
                    ["date"] = movement.Date.ToString("o"),
                    ["description"] = movement.Description,
                    ["type"] = movement.Type.ToString()
                });
            }

            root["stockBalances"] = balances;
            root["stockMovements"] = movements;
        }

        private static void LoadStock(JObject root)
        {
            foreach (Ingredient ingredient in GlobalData.Ingredients)
                GlobalData.StockBalances.Add(new StockBalance(ingredient));

            foreach (JToken item in GetArray(root, "stockBalances"))
            {
                int ingredientId = ReadInt(item, "ingredientId");
                Ingredient ingredient = GlobalData.Ingredients.Find(x => x.Id == ingredientId);
                if (ingredient == null)
                    continue;

                StockBalance balance = GlobalData.StockBalances.Find(
                    x => x.Ingredient.Id == ingredientId);

                decimal onHand = ReadDecimal(item, "onHand");
                decimal reserved = ReadDecimal(item, "reserved");

                if (onHand < 0 || reserved < 0 || reserved > onHand)
                    continue;

                balance.RestoreState(onHand, reserved);
            }

            foreach (JToken item in GetArray(root, "stockMovements"))
            {
                int id = ReadInt(item, "id");
                int ingredientId = ReadInt(item, "ingredientId");
                Ingredient ingredient = GlobalData.Ingredients.Find(x => x.Id == ingredientId);
                decimal quantity = ReadDecimal(item, "quantity");
                StockMovementType type;

                if (ingredient == null || quantity <= 0 ||
                    !Enum.TryParse(ReadString(item, "type"), out type))
                    continue;

                DateTime date;
                if (!DateTime.TryParse(ReadString(item, "date"), null,
                    System.Globalization.DateTimeStyles.RoundtripKind, out date))
                    date = DateTime.Now;

                GlobalData.StockMovements.Add(new StockMovement(
                    id, ingredient, quantity, type,
                    ReadString(item, "description"), date));
            }
        }
    }
}
