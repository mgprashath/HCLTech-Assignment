namespace ShapeHierarchy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- OOP Assessment: Question 2 ---\n");

            List<Shape> shapes = new List<Shape> {
                new Rectangle(width:10, height:20),
                new Circle(radius:5.4),
                new Rectangle(width:5.5, height:6.9)
            };

            foreach (Shape shape in shapes)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                shape.DisplayArea();
            }

            Console.ResetColor();
            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
