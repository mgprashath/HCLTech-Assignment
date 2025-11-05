using System;
using System.IO;

namespace FileWriter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                string directory = Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName;
                string file = directory + "\\File\\UserData.txt";

                Console.WriteLine("============= User Data =============\n");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your name: ");
                        string name = Console.ReadLine();
                        Console.Write("\nEnter your age: ");
                        int age = Convert.ToInt32(Console.ReadLine());
                        Console.Write("\nEnter your city: ");
                        string city = Console.ReadLine();

                        string data = $"Name: {name}\nAge: {age}\nCity: {city}\n--------------------\n";

                        File.AppendAllText(file, data);
                        
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Successfully Added to the File {Path.GetFileName(file)}");
                        Console.ResetColor();

                        Console.WriteLine("\nEnter 'q' to exit or enter any key to continue");
                        string input = Console.ReadLine();

                        if (input.Trim().ToLower() == "q")
                        {
                            break;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    catch(FormatException)
                    {
                        // Handle input data format issue
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Invalid Age, Please enter a valid number.");
                        Console.ResetColor();
                        continue;
                    }
                    catch (OverflowException)
                    {
                        // Handle input number size
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("The number entered is too large.");
                        Console.ResetColor();
                        continue;
                    }

                }
            }
            catch(UnauthorizedAccessException ex)
            {
                // Handle cases where the caller does not have the required permission
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Access denied to the file specified. \n{ex.Message}");
                Console.ResetColor();
            }
            catch (FileNotFoundException ex)
            {
                // Handle File exist or not
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"File Not Found. \n{ex.Message}");
                Console.ResetColor();
            }
            catch(DirectoryNotFoundException ex)
            {
                // Handle cases where the directory specified in the path doesn't exist
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Directory not found: \n{ex.Message}");
                Console.ResetColor();
            }
            catch (IOException ex)
            {
                // Handle general I/O errors (e.g., file is locked by another process)
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"File Reading error. \n{ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                // Catch any other unexpected exceptions
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred \n{ex.Message}");
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("\n--- Program Completed ---");
            }
        }
    }
}