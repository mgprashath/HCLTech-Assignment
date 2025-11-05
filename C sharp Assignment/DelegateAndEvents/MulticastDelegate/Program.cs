namespace MulticastDelegate
{
    public delegate void MathOperation(int a, int b);
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Multicast Dalegate Demo\n");

            MathOperation mathOperation = new MathOperation(Add);
            mathOperation += Subtract;
            mathOperation += Multiply;

            int x=12, y=8;

            Console.WriteLine($"Performing operation on {x} and {y}\n");
            mathOperation(x,y);

            Console.WriteLine("\nRemoving an operation\n");

            mathOperation -= Subtract;
            mathOperation(x,y);

            Console.WriteLine("Closing .....");
        }

        public static void Add(int a, int b)
        {
            Console.WriteLine($"{a} + {b} = {a+b}");
        }

        public static void Subtract(int a, int b)
        {
            Console.WriteLine($"{a} - {b} = {a - b}");
        }

        public static void Multiply(int a, int b)
        {
            Console.WriteLine($"{a} x {b} = {a * b}");
        }
    }
}