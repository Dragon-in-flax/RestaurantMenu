using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    //ИздательОтдел кадров
    public class HRPublisher : IObservable
    {
        private List<ISubscriber> _subscribers = new List<ISubscriber>();

        public void Subscribe(ISubscriber subscriber)
        {
            if (!_subscribers.Contains(subscriber))
            {
                _subscribers.Add(subscriber);
            }
        }

        public void Unsubscribe(ISubscriber subscriber)
        {
            _subscribers.Remove(subscriber);
        }

        public void Notify(string message)
        {
            //Push-модель – Издатель сам формирует строку сообщения и
            //передает ее в метод Update подписчику.
            foreach (var sub in _subscribers)
            {
                sub.Update($"Кадровое уведомление для {sub.Name}: {message}");
            }
        }
    }
}
