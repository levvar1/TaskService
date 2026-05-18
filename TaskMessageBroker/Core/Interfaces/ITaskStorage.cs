using System.Threading.Tasks;
using TaskMessageBroker.Core.Models;

namespace TaskMessageBroker.Core.Interfaces
{
    public interface ITaskStorage
    {
        Task SaveAsync<T>(TaskMessage<T> task);
    }
}