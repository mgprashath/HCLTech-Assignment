using System.Reflection.PortableExecutable;

namespace WordCounter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string directory = Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName;
            string path = directory + "\\File\\Words.txt";

            Console.WriteLine("============= User Data =============\n");

            StreamReader streamReader = null;           

            try
            {
                Console.WriteLine("Reading from file...");
                streamReader = new StreamReader(path);

                string line;
                int lineCount = 0;
                int wordCount = 0;

                while ((line=streamReader.ReadLine())!= null)
                {
                    lineCount++;
                    wordCount += line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                }

                Console.WriteLine($"Line Count: {lineCount}\nWord Count: {wordCount}");

                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally { 
                if (streamReader != null)
                {
                    streamReader.Close();
                    Console.WriteLine("FileClosed");
                }

                Console.WriteLine("Program Closed");
            }
        }
    }
}