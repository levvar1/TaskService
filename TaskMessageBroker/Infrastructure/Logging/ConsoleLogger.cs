using System;
using TaskMessageBroker.Core.Interfaces;

namespace TaskMessageBroker.Infrastructure.Logging
{
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("[LOG] " + message);
        }
    }
}