using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TaskMessageBroker.Core.Interfaces;
using TaskMessageBroker.Core.Models;

namespace TaskMessageBroker.Core.Services
{
    public class MessageBroker<T>
    {
        private readonly ConcurrentQueue<TaskMessage<T>> _queue = new ConcurrentQueue<TaskMessage<T>>();
        private readonly List<ITaskObserver> _observers = new List<ITaskObserver>();
        private readonly ITaskStorage _storage;
        private readonly ILogger _logger;

        // Потокобезопасные счетчики результатов
        private int _successfulCount = 0;
        private int _failedCount = 0;

        public int SuccessfulCount => _successfulCount;
        public int FailedCount => _failedCount;

        public MessageBroker(ITaskStorage storage, ILogger logger)
        {
            _storage = storage;
            _logger = logger;
        }

        public void RegisterObserver(ITaskObserver observer)
        {
            _observers.Add(observer);
        }

        private void NotifyObservers(TaskMessage<T> task)
        {
            foreach (var observer in _observers)
            {
                observer.OnTaskStateChanged(task);
            }
        }

        public void Enqueue(T payload)
        {
            var task = new TaskMessage<T> { Payload = payload };
            _queue.Enqueue(task);
        }

        public void StartProcessing(int workerCount, Func<T, Task> processor, CancellationToken ct)
        {
            for (int i = 0; i < workerCount; i++)
            {
                Task.Run(() => WorkerLoop(processor, ct), ct);
            }
        }

        private async Task WorkerLoop(Func<T, Task> processor, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                TaskMessage<T> task;
                if (_queue.TryDequeue(out task))
                {
                    task.State = TaskState.InProgress;
                    NotifyObservers(task);

                    try
                    {
                        await processor(task.Payload);
                        task.State = TaskState.Completed;
                        await _storage.SaveAsync(task);
                        NotifyObservers(task);

                        // Безопасно увеличиваем счетчик успехов в многопоточной среде
                        Interlocked.Increment(ref _successfulCount);
                    }
                    catch (Exception ex)
                    {
                        _logger.Log("Ошибка выполнения " + task.Id + ": " + ex.Message);
                        HandleFailure(task);
                    }
                }
                else
                {
                    await Task.Delay(1, ct); // Уменьшили задержку для быстрого стресс-теста
                }
            }
        }

        private void HandleFailure(TaskMessage<T> task)
        {
            if (task.RetryCount < 3)
            {
                task.RetryCount++;
                task.State = TaskState.Retrying;
                NotifyObservers(task);
                _queue.Enqueue(task);
            }
            else
            {
                task.State = TaskState.Failed;
                NotifyObservers(task);
                _logger.Log("Крах: Задача " + task.Id + " отправлена в Dead Letter.");

                // Безопасно увеличиваем счетчик окончательных сбоев
                Interlocked.Increment(ref _failedCount);
            }
        }
    }
}