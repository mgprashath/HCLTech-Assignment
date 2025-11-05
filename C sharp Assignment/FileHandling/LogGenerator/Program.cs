namespace LogGenerator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("======== Log Generator ========\n");

            try
            {
                Logger.Info("Application Started");
                Logger.Warning("Low Disk Space");
                Logger.Error("Database connection failed");

                // Simulation

                Random random = new Random();
                int x = random.Next(0,5);
                if (x == 3) throw new InvalidOperationException("System Fault");

                Logger.Info("System ok");
            }
            catch (Exception ex)
            {
                Logger.Error($"Unhandled Exception: {ex.ToString()}");
            }
            finally
            {
                Logger.Info("Application Terminated");
                Console.WriteLine("Logging success");
            }
        }
    }
}