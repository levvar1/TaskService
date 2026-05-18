using System;
using System.Threading.Tasks;
using TaskMessageBroker.Core.Interfaces;
using TaskMessageBroker.Core.Models;

namespace TaskMessageBroker.Infrastructure.Storage
{
    public class DbTaskStorage : ITaskStorage
    {
        private static readonly Random _random = new Random();

        public Task SaveAsync<T>(TaskMessage<T> task)
        {
            if (_random.Next(0, 5) == 0)
            {
                throw new Exception("Ошибка подключения к Базе Данных!");
            }
            return Task.CompletedTask;
        }
    }
}