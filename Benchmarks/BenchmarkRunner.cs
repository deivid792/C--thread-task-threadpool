using System.Diagnostics;
using Workers;
using Utils;

namespace Benchmarks
{
    public static class BenchmarkRunner
    {
        public static (string Name, long TimeMs, long MemoryKb, double CpuPct) RunBenchmark(string method, int n)
        {
            Console.WriteLine($"\nIniciando: {method}");
            var tracker = new CpuMemoryTracker();
            tracker.Start();

            var sw = Stopwatch.StartNew();

            switch (method)
            {
                case "Threads Puras":
                    TaskProcessor.ProcessWithThreads(n);
                    break;
                case "Tasks":
                    TaskProcessor.ProcessWithTasks(n);
                    break;
                case "ThreadPool":
                    TaskProcessor.ProcessWithThreadPool(n);
                    break;
            }

            long memUsedKb = tracker.GetMemoryUsageKB();
            double cpuPct = tracker.GetCpuPercentage(sw.Elapsed);


            Console.WriteLine($"{method} finalizado em {sw.ElapsedMilliseconds} ms, memória: {memUsedKb} KB, CPU aprox.: {cpuPct:F1}%");

            return (method, sw.ElapsedMilliseconds, memUsedKb, cpuPct);
        }
    }
}
