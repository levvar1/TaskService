using TaskMessageBroker.Core.Models;

namespace TaskMessageBroker.Core.Interfaces
{
    public interface ITaskObserver
    {
        void OnTaskStateChanged<T>(TaskMessage<T> task);
    }
}