namespace Workers
{
    public static class WorkSimulator
    {
        public static void SimulateWork(int index)
        {
            int[] data = new int[1_000_000];
            for (int i = 0; i < data.Length; i++)
                data[i] = i;

            long sum = 0;
            foreach (var val in data)
                sum += val;

            Thread.Sleep(50);
        }
    }
}
