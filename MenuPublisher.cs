using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public class MenuPublisher : IObservable
    {
        //Список всех подписчиков
        private List<ISubscriber> _subscribers = new List<ISubscriber>();

        //Метод подписки
        public void Subscribe(ISubscriber subscriber)
        {
            if(!_subscribers.Contains(subscriber)) //Проверка на повтор подписчика
            {
                _subscribers.Add(subscriber);
            }
        }

        // Метод отписки
        public void Unsubscribe(ISubscriber subscriber)
        {
            _subscribers.Remove(subscriber);
        }

        // Метод, который вызывается, когда происходит СОБЫТИЕ (добавили блюдо)
        public void Notify(string message)
        {
            // Проходится по всем подписчикам и отправляем им сообщение
            foreach (var sub in _subscribers)
            {
                sub.Update($"Уважаемый(ая) {sub.Name}! {message}");
            }
        }
    }
}
