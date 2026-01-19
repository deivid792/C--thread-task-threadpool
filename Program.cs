using Benchmarks;


class Program
{
    static void Main()
    {
        int[] taskCounts = { 10, 20, 50, 100 };
        string[] methods = { "Threads Puras", "Tasks", "ThreadPool" };

        Console.WriteLine("====== Benchmark Multithreading Profissional ======\n");

        foreach (var count in taskCounts)
        {
            Console.WriteLine($"\n--- Teste com {count} tarefas ---\n");

            var results = new (string Name, long TimeMs, long MemoryKb, double CpuPct)[methods.Length];

            for (int i = 0; i < methods.Length; i++)
            {
                results[i] = BenchmarkRunner.RunBenchmark(methods[i], count);
            }

            ChartDrawer.DrawBarChart(results);
        }

        Console.WriteLine("\n====== Benchmark Concluído ======");
        Console.ReadLine();
    }
}
