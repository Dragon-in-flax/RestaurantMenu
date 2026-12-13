using System;
using System.Globalization;
using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    public static partial class DataStorage
    {
        private static string ReadString(JToken token, string property, string fallback = "")
        {
            JToken value = token[property];
            return value == null ? fallback : value.ToString();
        }

        private static int ReadInt(JToken token, string property, int fallback = 0)
        {
            int result;
            return int.TryParse(ReadString(token, property), out result) ? result : fallback;
        }

        private static decimal ReadDecimal(JToken token, string property, decimal fallback = 0)
        {
            decimal result;
            return decimal.TryParse(ReadString(token, property),
                NumberStyles.Number, CultureInfo.InvariantCulture, out result)
                ? result : fallback;
        }

        private static bool ReadBool(JToken token, string property, bool fallback = false)
        {
            bool result;
            return bool.TryParse(ReadString(token, property), out result) ? result : fallback;
        }

        private static JArray GetArray(JObject root, string property)
        {
            JToken token = root[property];
            return token as JArray ?? new JArray();
        }

        private static string DecimalText(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
