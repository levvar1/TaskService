using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using TaskMessageBroker.Core.Services;
using TaskMessageBroker.Infrastructure.Logging;
using TaskMessageBroker.Infrastructure.Storage;
using TaskMessageBroker.Presentation.Observers;

namespace TaskMessageBroker.Presentation
{
    class Program
    {
        static void Main(string[] args)
        {
            RunStressTest().GetAwaiter().GetResult();
        }

        static async Task RunStressTest()
        {
            Console.WriteLine("--- Сборка системы через DI ---");

            var logger = new ConsoleLogger();
            var storage = new DbTaskStorage();
            var uiObserver = new UiNotificationObserver();

            var broker = new MessageBroker<string>(storage, logger);
            broker.RegisterObserver(uiObserver);

            Console.WriteLine("\n--- Запуск Стресс-Теста: 10 000 задач ---");
            for (int i = 0; i < 10000; i++)
            {
                broker.Enqueue("Данные_Задачи_" + i);
            }

            var cts = new CancellationTokenSource();

            // Включаем таймер прямо перед запуском потоков-воркеров
            Stopwatch stopwatch = Stopwatch.StartNew();

            broker.StartProcessing(4, async (payload) =>
            {
                await Task.Delay(1);
            }, cts.Token);

            // Даем системе время обработать задачи
            await Task.Delay(4000);

            // Останавливаем воркеры и таймер
            cts.Cancel();
            stopwatch.Stop();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Тест завершен. Система успешно остановлена.");
            Console.WriteLine("Итоговое время выполнения: " + stopwatch.Elapsed.TotalSeconds.ToString("F2") + " сек");
            Console.WriteLine("Всего успешных задач (Completed): " + broker.SuccessfulCount);
            Console.WriteLine("Всего неуспешных задач (Failed/DLQ): " + broker.FailedCount);
            Console.WriteLine("==================================================");

            Console.ReadLine();
        }
    }
}
