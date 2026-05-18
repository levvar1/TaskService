using System;

namespace TaskMessageBroker.Core.Models
{
    public class TaskMessage<T>
    {
        public Guid Id { get; set; }
        public TaskState State { get; set; }
        public int RetryCount { get; set; }
        public T Payload { get; set; }

        public TaskMessage()
        {
            Id = Guid.NewGuid();
            State = TaskState.New;
            RetryCount = 0;
        }
    }
}