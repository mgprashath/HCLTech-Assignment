using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncBackgroundOperations
{
    public class Program
    {
        private static readonly object _consoleLock = new();

        public static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("====== Asynchronous Background Operations ======\n");

            // Simulate multiple background operations
            var tasks = new List<TaskResult>
            {
                new("File Download"),
                new("File Copy"),
                new("File Processing")
            };

            Stopwatch totalSw = Stopwatch.StartNew();

            var runningTasks = tasks.Select(RunOperationAsync).ToList();

            await Task.WhenAll(runningTasks);

            totalSw.Stop();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAll operations completed!\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("====== Summary ======\n");
            foreach (var t in runningTasks.Select(t => t.Result))
            {
                Console.WriteLine($"{t.Name,-20} : Completed in {t.Duration.TotalSeconds:F2} s");
            }
            Console.WriteLine($"\nTotal time: {totalSw.Elapsed.TotalSeconds:F2} s");
            Console.ResetColor();
        }

        private static async Task<TaskResult> RunOperationAsync(TaskResult taskInfo)
        {
            Stopwatch sw = Stopwatch.StartNew();
            var rand = new Random();

            for (int i = 1; i <= 10; i++)
            {
                await Task.Delay(rand.Next(400, 1000)); 
                ReportProgress(taskInfo.Name, i * 10);
            }

            sw.Stop();
            taskInfo.Duration = sw.Elapsed;
            ReportProgress(taskInfo.Name, 100, done: true);

            return taskInfo;
        }

        // Shared method to report progress safely
        private static void ReportProgress(string taskName, int percent, bool done = false)
        {
            lock (_consoleLock)
            {
                Console.ForegroundColor = done ? ConsoleColor.Green : ConsoleColor.Cyan;
                string result = string.Empty;
                if (done)
                {
                   result= $"{taskName,-20} : Completed (100%)";
                }
                else
                {
                    result = $"{taskName,-20} : {percent,3}% complete";
                }

                Console.WriteLine(result);
                Console.ResetColor();
            }
        }

        public class TaskResult
        {
            public string Name { get; }
            public TimeSpan Duration { get; set; }

            public TaskResult(string name)
            {
                Name = name;
            }
        }
    }
}
