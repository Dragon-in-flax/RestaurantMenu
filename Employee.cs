using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class Employee : ISubscriber
    {
        public string Name { get; set; }
        public string Role { get; set; } //Официант / Повар

        //Свойства для отслеживания состояния подписки активна или нет
        public bool IsSubscribedToMenu { get; set; } = false;
        public bool IsSubscribedToHR { get; set; } = false;

        //Личная история подписчика
        public List<string> History { get; set; } = new List<string>();

        public Employee(string name, string role)
        {
            Name = name;
            Role = role;
        }

        public void Update(string message)
        {
            History.Add(message);
        }

        public List<string> GetHistory()
        {
            return History;
        }
    }
}
