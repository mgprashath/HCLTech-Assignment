namespace StudentDictionary
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Dictionary<int, string> student = new Dictionary<int, string>();

            student.Add(101, "Kamal Perera");
            student.Add(102, "Jhon Doe");
            student.Add(103, "Ann Doe");
            student.Add(104, "Jessica Simpson");
            student.Add(105, "Britney Williams");
            student.Add(106, "Damian Jhon");
            student.Add(107, "Carl Webber");

            Console.WriteLine("\n----- All Students --------");
            DisplayStudent(student);
            Console.WriteLine("---------------------------\n");

            while (true)
            {            
                Console.WriteLine("----- Student Application -----\n");
                Console.WriteLine("Select an option\n");
                Console.WriteLine("1. Search");
                Console.WriteLine("2. Add");
                Console.WriteLine("3. Exit");

                Console.Write("\n\nEnter option: ");

                string? option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.WriteLine("\nSearching...\n");
                        Console.Write("\nEnter Roll ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int rollId))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid Roll Id\n");
                            Console.ResetColor();
                            continue;
                        }
                        var selStudent = student.Where(x => x.Key == rollId).ToDictionary(x=>x.Key, x=>x.Value);
                        DisplayStudent(selStudent);
                        break;
                    case "2":
                        Console.WriteLine("\nAdding...\n");
                        Console.Write("\nEnter Roll ID: ");
                        
                        if (!int.TryParse(Console.ReadLine(), out rollId))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid Roll Id\n");
                            Console.ResetColor();
                            continue;
                        }

                        if (student.ContainsKey(rollId))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Roll Id already exist.");
                            Console.ResetColor();
                            continue;
                        }
                        Console.Write("\nEnter Student Name: ");

                        string? studentName = Console.ReadLine();
                        if (string.IsNullOrEmpty(studentName))
                        {
                            Console.WriteLine("\nInvalid Name\n");
                            continue;
                        }
                        Console.ForegroundColor = ConsoleColor.Green;
                        student.Add(rollId, studentName);
                        Console.WriteLine("\nSuccessfully Added\n");
                        DisplayStudent(student);
                        Console.ResetColor();
                        break;
                    case "3":
                        Console.WriteLine("\nShutting down...");
                        break;
                    default:
                        Console.WriteLine("\nInvalid option selected, Please try again\n");
                        continue;
                }
            }
        }

        public static void DisplayStudent(Dictionary<int,string> student)
        {
            Console.WriteLine("\n----- Student Details --------");
            Console.ForegroundColor= ConsoleColor.Yellow;

            foreach (var item in student)
            {
                Console.WriteLine($"Role No: {item.Key}, Name: {item.Value}");
            }

            Console.WriteLine("---------------------------\n");
            Console.ResetColor();
        }
    }
}