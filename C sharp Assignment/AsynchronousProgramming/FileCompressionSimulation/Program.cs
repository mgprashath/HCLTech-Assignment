using System.Diagnostics;

namespace FileCompressionSimulation
{
    public class Program
    {
       public async static Task Main(string[] args)
       {
            Console.WriteLine("====== Compression Async ======\n");

            List<string> files = new List<string> { 
                "report.docx",
                "myPresentation.ppt",
                "profilePic.jpg",
                "database.db",
                "hello.mp3",
                "topgun.mp4"
            };

            Stopwatch totalSw = Stopwatch.StartNew();

            var tasks = files.Select(CompressFileAsyn).ToList();

            await Task.WhenAll(tasks);
            totalSw.Stop();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"All orders completed in {totalSw.Elapsed.TotalSeconds:F2}\n");
            Console.ResetColor();

        }

        public static Task CompressFileAsyn(string fileName)
        {
            return Task.Run(
                async() =>
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Compressing file {fileName}...\n");
                    Console.ResetColor();
                    int delay = Random.Shared.Next(1500, 4000);
                    await Task.Delay(delay);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{fileName} is compressed in {delay} ms.\n");
                    Console.ResetColor();
                }
            );
        }
    }
}