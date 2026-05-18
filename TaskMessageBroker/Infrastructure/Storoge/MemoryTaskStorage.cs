using System.Threading.Tasks;
using TaskMessageBroker.Core.Interfaces;
using TaskMessageBroker.Core.Models;

namespace TaskMessageBroker.Infrastructure.Storage
{
    public class MemoryTaskStorage : ITaskStorage
    {
        public Task SaveAsync<T>(TaskMessage<T> task)
        {
            return Task.CompletedTask;
        }
    }
}