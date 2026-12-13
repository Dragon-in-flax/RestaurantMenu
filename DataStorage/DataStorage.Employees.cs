using Newtonsoft.Json.Linq;

namespace RestaurantMenu
{
    public static partial class DataStorage
    {
        private static void SaveEmployees(JObject root)
        {
            JArray array = new JArray();

            foreach (Employee employee in GlobalData.Employees)
            {
                JArray history = new JArray();
                foreach (string message in employee.History)
                    history.Add(message);

                array.Add(new JObject
                {
                    ["name"] = employee.Name,
                    ["role"] = employee.Role,
                    ["subscribedToMenu"] = employee.IsSubscribedToMenu,
                    ["subscribedToHR"] = employee.IsSubscribedToHR,
                    ["history"] = history
                });
            }

            root["employees"] = array;
        }

        private static void LoadEmployees(JObject root)
        {
            GlobalData.MenuPub = new MenuPublisher();
            GlobalData.HrPub = new HRPublisher();

            foreach (JToken item in GetArray(root, "employees"))
            {
                string name = ReadString(item, "name");
                string role = ReadString(item, "role");

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                Employee employee = new Employee(name, role);
                employee.IsSubscribedToMenu = ReadBool(item, "subscribedToMenu");
                employee.IsSubscribedToHR = ReadBool(item, "subscribedToHR");

                foreach (JToken message in item["history"] as JArray ?? new JArray())
                    employee.History.Add(message.ToString());

                GlobalData.Employees.Add(employee);

                if (employee.IsSubscribedToMenu)
                    GlobalData.MenuPub.Subscribe(employee);

                if (employee.IsSubscribedToHR)
                    GlobalData.HrPub.Subscribe(employee);
            }
        }
    }
}
