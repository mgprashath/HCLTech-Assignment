namespace ECommerceCart
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Dictionary<string, int> cart = new Dictionary<string, int>();

            Console.WriteLine("======== ECommerce Cart ========\n");

            while (true)
            {
                Console.WriteLine("Choose an option:\n");
                Console.WriteLine("1. Add Items");
                Console.WriteLine("2. Remove Items");
                Console.WriteLine("3. Update Items");
                Console.WriteLine("4. Display Cart");
                Console.WriteLine("5. Exit\n");
                Console.Write("Enter choice (1–5): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("\nEnter Item Name: ");
                        string itemName = Console.ReadLine();
                        if (string.IsNullOrEmpty(itemName))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nIncorrect item name");
                            Console.ResetColor();
                            continue;
                        }
                        Console.Write("\nEnter Quantity: ");
                        if (!int.TryParse(Console.ReadLine(), out int quantity))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nIncorrect quantity");
                            Console.ResetColor();
                            continue;
                        }
                        cart.Add(itemName, quantity);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nSuccessfully added to the cart");
                        Console.ResetColor();
                        break;
                    case "2":                       
                        Console.WriteLine($"\nSelect an item number to remove (1-{cart.Count})\n");
                        int index = 1;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        foreach (var item in cart)
                        {
                            Console.WriteLine($"{index}. {item.Key} x {item.Value}");
                            index++;
                        }
                        Console.WriteLine("\n---------------------------");
                        Console.ResetColor();
                        Console.Write("\nEnter Item Number: ");
                        if (!int.TryParse(Console.ReadLine(), out int option) || option < 1 || option > cart.Count)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid Item Number\n");
                            Console.ResetColor();
                            continue;
                        }
                        cart.Remove(cart.ElementAt(option).Key);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Item Removed successfully..");
                        Console.ResetColor();
                        break;
                    case "3":
                        Console.Write("\nEnter Item Name to Change Quantity: ");
                        itemName = Console.ReadLine();
                        if (string.IsNullOrEmpty(itemName))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nIncorrect item name");
                            Console.ResetColor();
                            continue;
                        }
                        if (cart.ContainsKey(itemName))
                        {
                            Console.Write("\nEnter New Quantity: ");
                            if (!int.TryParse(Console.ReadLine(), out quantity))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\nIncorrect quantity");
                                Console.ResetColor();
                                continue;
                            }
                            cart[itemName]= quantity;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nSuccessfully changed");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nCouldn't find any items in the cart");
                            Console.ResetColor();
                        }
                        break;
                    case "4":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n------ My cart items ------\n");
                        foreach (var item in cart)
                        {
                            Console.WriteLine($"- {item.Key} x {item.Value}");
                        }
                        Console.WriteLine("\n---------------------------");
                        Console.ResetColor();
                        break;
                    case "5":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("\nClosing app..");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Input\n");
                        Console.ResetColor();
                        continue;
                }
            }
        }
    }
}