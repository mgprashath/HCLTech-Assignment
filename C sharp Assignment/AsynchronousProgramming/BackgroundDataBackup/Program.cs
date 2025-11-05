using System.Diagnostics;

namespace BackgroundDataBackup
{
    public class Program
    {
        private static CancellationTokenSource _cts = new CancellationTokenSource();
        private static bool _isBackupRunning = false;
        private static readonly object _lock = new object();
        public static void Main(string[] args)
        {
            Console.WriteLine("====== Background data backup ======\n");

            bool exit = false;

            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Start Backup");
            Console.WriteLine("2. Check Backup Status");
            Console.WriteLine("3. Stop Backup");
            Console.WriteLine("4. Exit");
            Console.Write("\nEnter your choice:");

            while (!exit)
            {               
                string? input = Console.ReadLine();
                Console.WriteLine("");

                switch (input)
                {
                    case "1":
                        if (_isBackupRunning)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Backup is still running");
                            Console.ResetColor();
                        }
                        else
                        {
                            _cts = new CancellationTokenSource();
                            _ = RunBackUpAsync(_cts.Token);
                        }
                        break;
                    case "2":
                        if (_isBackupRunning)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Backup is in progress...");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                        }
                        else
                        {
                            Console.WriteLine("No backup is running");
                        }
                        break;
                    case "3":
                        if (_isBackupRunning)
                        {
                            _cts.Cancel();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Backup stopped");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine("No backup is running");
                        }
                        break;
                    case "4":
                        if (_isBackupRunning)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Please stop the backup before exiting");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                        }
                        else
                        {
                            exit = true;
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }

            Console.WriteLine("Exiting.........");
        }

        public static async Task RunBackUpAsync(CancellationToken cancellationToken)
        {
            _isBackupRunning = true;

            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                Console.ForegroundColor= ConsoleColor.Yellow;
                Console.WriteLine("\n\nBackup Started.....\n");

                for (int i = 0; i <= 30; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Console.WriteLine($"Backing up file {i}");
                    await Task.Delay(1000 + i * 150, cancellationToken);
                }
                stopwatch.Stop();
                Console.WriteLine($"Backup completed in {stopwatch.Elapsed.TotalSeconds:F2}");
                Console.ResetColor();
            }
            catch (OperationCanceledException)
            {
                stopwatch.Stop();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Backup cancelled after {stopwatch.Elapsed.TotalSeconds:F2}");
                Console.ResetColor();
            }
            finally
            {
                _isBackupRunning = false;
            }
        }
    }
}
