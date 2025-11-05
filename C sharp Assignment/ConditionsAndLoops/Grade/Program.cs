namespace Grade
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Title = "Student Grade Calculator";
            Console.WriteLine("------- Student Grade Calculator! ---------");
            Console.WriteLine("");

            while (true)
            {
                Console.Write("Press Enter to input a student's mark or type 'exit' to quit: ");
                Console.WriteLine("");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    continue;
                }

                if (input != null && input.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                }

                int mark = GetValidatedMark();
                string grade = GetGrade(mark);

                Console.WriteLine("------------------------------------------");
                Console.WriteLine("");
                Console.WriteLine($"The student's mark is: {mark}");
                Console.WriteLine($"The student's grade is: {grade}");
                Console.WriteLine("");
            }

        }

        public static int GetValidatedMark()
        {
            int mark;
            while (true)
            {
                Console.Write("Enter the student's mark (0-100): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out mark) && mark >= 0 && mark <= 100)
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
                    Console.ResetColor();
                }
            }
            return mark;
        }

        public static string GetGrade(int mark)
        {
            if (mark>=90)
            {
                return "A+ (Distinction)";
            }
            else if (mark>=80)
            {
                return "A";
            }
            else if (mark>=70)
            {
                return "B";
            }
            else if (mark>=60)
            {
                return "C";
            }
            else if (mark>=50)
            {
                return "D";
            }
            else if (mark>=40)
            {
                return "E";
            }
            else
            {
                return "F";
            }
        }
    }
}