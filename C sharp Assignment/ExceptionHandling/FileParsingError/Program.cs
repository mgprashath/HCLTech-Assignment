using System;
using System.IO;

namespace FileParsingError
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("===== File Parsing Error Handling =====\n");

            string? curDirectory = Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName;
            string? file = curDirectory + "\\numbers.txt";

            StreamReader reader = null;

            try
            {
                Console.WriteLine("Reading from file...");
                reader = new StreamReader(file);

                decimal sum = 0;
                string? line;
                int lineNumber=0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    decimal number = Convert.ToDecimal(line);
                    sum += number;
                }

                Console.WriteLine($"Sum of all numbers: {sum}");

            }
            catch(FileNotFoundException ex)
            {
                Console.WriteLine($"Error: File {file} is not found");
                Console.WriteLine(ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error: File {file} Invalid number formats are detected");
                Console.WriteLine(ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error: File {file} IO Error");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                if (reader!=null)
                {
                    reader.Close();
                    Console.WriteLine("FileClosed");
                }

                Console.WriteLine("Program Closed");
            }
        }
    }
}