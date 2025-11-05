namespace BasicDelegate
{
    public delegate int MathOperation(int a, int b);
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Basic Dalegate Demo\n");

            MathOperation addOperation = new MathOperation(Add);
            MathOperation subtractOperation = new MathOperation(Subtract);

            int a = 10;
            int b = 8;

            Console.WriteLine($"{a} + {b} = {addOperation(a, b)}");
            Console.WriteLine($"{a} - {b} = {subtractOperation(a, b)}");

            MathOperation multiply = (a,b) => a* b;

            Console.WriteLine($"{a} x {b} = {multiply(a, b)}");
        }

        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }
    }
}