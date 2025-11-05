namespace RestaurantOrderingSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Restaurant Ordering System!");
            Console.WriteLine("");

            Menu menu = new Menu("Restaurant Menu");

            while (true)
            {
                Console.WriteLine("1. Add Food Item");
                Console.WriteLine("2. List Items");
                Console.WriteLine("3. Remove Food Item");
                Console.WriteLine("4. Clear Menu");
                Console.WriteLine("5. Display Menu");
                Console.WriteLine("6. Place Order");
                Console.WriteLine("7. Discount Settings");
                Console.WriteLine("8. Exit");
                Console.Write("\nPlease select an option: ");

                string? input = Console.ReadLine();
                if (input == "7")
                {
                    Console.WriteLine("\nExiting the system. Goodbye!");
                    break;
                }

                if (input == null)
                {
                    Console.WriteLine("\nInvalid input. Please try again.");
                    continue;
                }

                if (menu == null)
                {
                    menu = new Menu("Restaurant Menu");
                }

                switch (input)
                {
                    case "1":
                        Food food = CreateFoodItem();
                        menu.AddFoodItem(food);
                        Console.WriteLine("\nFood item added successfully.");
                        break;
                    case "2":
                        Console.WriteLine("\nDisplaying item list...\n");
                        if (menu.FoodItems.Count == 0)
                        {
                            Console.WriteLine("No items to Display.");
                            break;
                        }
                        int ind = 1;
                        Console.WriteLine("-------------------------------------------");
                        foreach (Food foodItem in menu.FoodItems)
                        {
                            Console.WriteLine($"{ind}: {foodItem.Name} {foodItem.Quantity} x {foodItem.Price}");
                            ind++;
                        }
                        Console.WriteLine("-------------------------------------------");
                        break;
                    case "3":
                        Console.WriteLine("\nRemoving an item...\n");
                        if (menu.FoodItems.Count == 0)
                        {
                            Console.WriteLine("\nNo items to remove.");
                            break;
                        }
                        int id = 1;
                        Console.WriteLine("\nEnter the item number to remove: ");
                        foreach (Food item in menu.FoodItems)
                        {
                            Console.WriteLine($"{id}. {item.Name}");
                            id++;
                        }

                        int ItemId = 0;
                        while (!int.TryParse(Console.ReadLine(), out ItemId))
                        {
                            Console.WriteLine("\nInvalid input. Please enter a valid item number: ");
                        }
                        bool result = menu.RemoveFoodItem(menu.FoodItems[ItemId - 1]);
                        if (result)
                        {
                            Console.WriteLine("\nItem removed successfully.");
                        }
                        else
                        {
                            Console.WriteLine("\nItem not found and failed to remove item. Please try again.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("\nClearing menu...\n");
                        if (menu == null || menu.FoodItems.Count == 0)
                        {
                            Console.WriteLine("\nNo items in the menu to clear.");
                            break;
                        }
                        menu.Clear();
                        Console.WriteLine("\nMenu cleared successfully.");
                        break;
                    case "5":
                        Console.WriteLine("\nDisplaying current bill...\n");
                        Console.Clear();
                        menu.DisplayMenu();
                        break;
                    case "6":
                        Console.WriteLine("\nOrder Placing...\n");
                        if (menu == null || menu.FoodItems.Count == 0)
                        {
                            Console.WriteLine("\nNo items in the menu to place an order.");
                            break;
                        }
                        Console.WriteLine("\nOrder placed successfully.\n");
                        menu.DisplayMenu();
                        menu.Clear();
                        Console.WriteLine("\nMenu cleared successfully.\n");
                        Console.WriteLine("-------------------------------------------");
                        break;
                    case "7":
                        Console.WriteLine("\nDiscount settings...\n");
                        SetDiscountSettings(menu);
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Please try again.");
                        break;
                }

                Console.WriteLine("");

            }
        }

        public static void SetDiscountSettings(Menu menu)
        {
            while (true)
            {
                Console.Write("\nEnter discount percentage (e.g., 10 for 10%): ");
                if (!double.TryParse(Console.ReadLine(), out double discount))
                {
                    Console.WriteLine("\nInvalid input. Please enter a valid discount percentage.");
                    continue;
                }

                if(discount<0 || discount > 100)
                {
                    Console.WriteLine("\nInvalid input. Please enter a valid discount percentage.");
                    continue;
                }

                Console.Write("\nEnter discount threshold amount (e.g., Total bill over 1000): ");
                if (!double.TryParse(Console.ReadLine(), out double threshold))
                {
                    Console.WriteLine("\nInvalid input. Please enter a valid threshold amount.");
                    continue;
                }
                menu.SetDiscount(discount, threshold);
                Console.WriteLine("\nDiscount settings updated successfully.");
                break;
            }
        }

        public static Food CreateFoodItem()
        {
            Food food = new Food();
            while (true)
            {
                Console.WriteLine("\nAdding a new food item...");
                Console.Write("\nEnter food name: ");
              
                string? name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("\nFood name cannot be empty. Please try again.");
                    continue;
                }

                food.Name = name;

                Console.Write("\nEnter food description: ");
                string? description = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(description))
                {
                    Console.WriteLine("\nFood description cannot be empty. Please try again.");
                    continue;
                }

                food.Description = description;

                Console.Write("\nEnter food price: ");

                if (!double.TryParse(Console.ReadLine(), out double price))
                {
                    Console.Write("\nInvalid input. Please enter a valid price: ");
                    continue;
                }

                food.Price = price;              

                Console.Write("\nEnter food quantity: ");
                if (!double.TryParse(Console.ReadLine(), out double quantity))
                {
                    Console.Write("\nInvalid input. Please enter a valid quantity: ");
                    continue;
                }

                food.Quantity = quantity;
                break;
            }

            return food;
        }
    }
}