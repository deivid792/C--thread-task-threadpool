using System.Diagnostics;

namespace Utils
{
    public class CpuMemoryTracker
    {
        private Process _process;
        private long _memBefore;
        private TimeSpan _cpuBefore;

        public CpuMemoryTracker()
        {
            _process = Process.GetCurrentProcess();
        }

        public void Start()
        {
            _memBefore = GC.GetTotalMemory(true);
            _cpuBefore = _process.TotalProcessorTime;
        }

        public long GetMemoryUsageKB()
        {
            long memAfter = GC.GetTotalMemory(false);
            return (memAfter - _memBefore) / 1024;
        }

        public double GetCpuPercentage(TimeSpan elapsed)
        {
            TimeSpan cpuAfter = _process.TotalProcessorTime;
            return (cpuAfter - _cpuBefore).TotalMilliseconds / elapsed.TotalMilliseconds * 100;
        }
    }
}
