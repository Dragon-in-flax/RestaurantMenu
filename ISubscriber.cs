using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public interface ISubscriber //Интерфэйс подписчика/пользователя
    {
        string Name { get; }
        void Update(string message); //Получение уведомления
        List<string> GetHistory(); //Просмотр истории уведомлений
    }
}
