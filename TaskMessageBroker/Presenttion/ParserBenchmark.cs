using System;
using BenchmarkDotNet.Attributes;

namespace TaskMessageBroker.Presentation
{
    [MemoryDiagnoser]
    public class ParserBenchmark
    {
        private const string Command = "CMD:EXECUTE_TASK";

        [Benchmark(Baseline = true)]
        public string[] StandardSplit()
        {
            return Command.Split(':');
        }

        [Benchmark]
        public bool OptimizedSubStringParse()
        {
            // Заменено на Substring, так как Span недоступен по умолчанию в C# 7.3
            int idx = Command.IndexOf(':');
            if (idx == -1) return false;
            string cmdType = Command.Substring(idx + 1);
            return cmdType == "EXECUTE_TASK";
        }
    }
}