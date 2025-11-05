namespace NotificationSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Counter Event Example\n");

            Counter counter = new Counter(10);

            counter.onThresholdReached += Alert;

            for (int i = 0; i < 5; i++)
            {
                counter.Add(2);
                System.Threading.Thread.Sleep(400);
            }

            Console.WriteLine("--------- Program Completed -----------");
        }

        private static void Alert(object sender, ThresholdReachedEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Event Fired:  Threshold reached");
            Console.ResetColor();
        }
    }

    public class ThresholdReachedEventArgs : EventArgs
    {
        public int Threshold { get; }
        public int CurrentValue { get; set; }
        public ThresholdReachedEventArgs(int threshold, int currentValue)
        {
            Threshold = threshold;
            CurrentValue = currentValue;
        }
    }

    public class Counter
    {
        private int count;
        public int Threshold { get; }

        public event EventHandler<ThresholdReachedEventArgs> onThresholdReached;

        public Counter(int threshold)
        {
            Threshold = threshold;
        }

        public void Add(int value)
        {
            count += value;
            Console.WriteLine($"Counter: {count}");

            if (count>=Threshold)
            {
                onThresholdReached?.Invoke(this, new ThresholdReachedEventArgs(Threshold, count));
            }
        }
    }


}