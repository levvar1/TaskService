using System;
using TaskMessageBroker.Core.Interfaces;
using TaskMessageBroker.Core.Models;

namespace TaskMessageBroker.Presentation.Observers
{
    public class UiNotificationObserver : ITaskObserver
    {
        public void OnTaskStateChanged<T>(TaskMessage<T> task)
        {
            Console.WriteLine("[UI ИНТЕРФЕЙС] Задача " + task.Id + " -> статус: " + task.State);
        }
    }
}