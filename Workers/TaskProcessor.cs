namespace Workers
{
    public static class TaskProcessor
    {
        public static void ProcessWithThreads(int n)
        {
            if (n <= 0) return;

            Thread[] threads = new Thread[n];

            for (int i = 0; i < n; i++)
            {
                int index = i;
                threads[i] = new Thread(() => WorkSimulator.SimulateWork(index));
                threads[i].Start();
            }

            foreach (var t in threads)
                t.Join();
        }

        public static void ProcessWithTasks(int n)
        {
            if (n <= 0) return;

            Task[] tasks = new Task[n];

            for (int i = 0; i < n; i++)
            {
                int index = i;
                tasks[i] = Task.Run(() => WorkSimulator.SimulateWork(index));
            }

            Task.WaitAll(tasks);
        }

        public static void ProcessWithThreadPool(int n)
        {
            if (n <= 0) return;

            using (CountdownEvent countdown = new CountdownEvent(n))
            {
                for (int i = 0; i < n; i++)
                {
                    int index = i;
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        WorkSimulator.SimulateWork(index);
                        countdown.Signal();
                    });
                }

                countdown.Wait();
            }
        }
    }
}
