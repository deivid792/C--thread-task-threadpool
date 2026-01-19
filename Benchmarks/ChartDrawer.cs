namespace Benchmarks
{
    public static class ChartDrawer
    {
        public static void DrawBarChart((string Name, long TimeMs, long MemoryKb, double CpuPct)[] results)
        {
            long maxTime = 0;
            long maxMem = 0;
            double maxCpu = 0;

            foreach (var r in results)
            {
                if (r.TimeMs > maxTime) maxTime = r.TimeMs;
                if (r.MemoryKb > maxMem) maxMem = r.MemoryKb;
                if (r.CpuPct > maxCpu) maxCpu = r.CpuPct;
            }

            Console.WriteLine("\nTempo de execução (ms):");
            foreach (var r in results)
            {
                int barLength = (int)((r.TimeMs / (double)maxTime) * 50);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{r.Name.PadRight(12)} | {new string('█', barLength)} {r.TimeMs} ms");
            }

            Console.WriteLine("\nMemória usada (KB):");
            foreach (var r in results)
            {
                int barLength = (int)((r.MemoryKb / (double)maxMem) * 50);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{r.Name.PadRight(12)} | {new string('█', barLength)} {r.MemoryKb} KB");
            }

            Console.WriteLine("\nCPU aprox. (%):");
            foreach (var r in results)
            {
                int barLength = (int)((r.CpuPct / maxCpu) * 50);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{r.Name.PadRight(12)} | {new string('█', barLength)} {r.CpuPct:F1}%");
            }

            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
