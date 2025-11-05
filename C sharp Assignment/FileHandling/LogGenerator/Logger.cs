using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogGenerator
{
    public static class Logger
    {
        private static string path = string.Empty; 

        static Logger()
        {
            path = Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName + "\\File\\Log.txt";
        }

        public static void Log(string level, string message)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string formatted = $"[{timestamp}] [{level}] {message}";

                File.AppendAllText(path, formatted + Environment.NewLine);
            }
            catch(IOException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }

        public static void Info(string message) => Log("INFO", message);
        public static void Error(string message) => Log("ERROR", message);
        public static void Warning(string message) => Log("WARNINIG", message);
    }
}
