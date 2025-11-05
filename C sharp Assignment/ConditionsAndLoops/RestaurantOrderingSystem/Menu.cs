using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantOrderingSystem
{
    public class Menu
    {
        public List<Food> FoodItems { get; set; } = new List<Food>();
        private string? Name { get; set; }
        private double Discount { get; set; } = 0;
        private double DiscountThreshold { get; set; } = 0;

        public Menu(string name, double discount = 0, double discountThreshold = 0)
        {
            Name = name;
            FoodItems = new List<Food>();
            Discount = discount;
            DiscountThreshold = discountThreshold;
        }

        public void AddFoodItem(Food food)
        {
            FoodItems?.Add(food);
        }

        public bool RemoveFoodItem(Food food)
        {
            return FoodItems?.Remove(food) ?? false;
        }

        public void Clear()
        {
            FoodItems?.Clear();
        }

        public void SetDiscount(double discount, double threshold)
        {
            Discount = discount;
            DiscountThreshold = threshold;
        }

        public void DisplayMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("================ Final Receipt ====================");
            Console.WriteLine("");
            Console.WriteLine($"Menu: {Name}");

            if (FoodItems == null || FoodItems.Count == 0)
            {
                Console.WriteLine("\n\nNo Items ordered. Transaction cancelled");
                Console.WriteLine("===================================================");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor= ConsoleColor.White;

            double discountAmount = 0.0; 
            double preDiscountTotal = FoodItems.Sum(item => item.Price * item.Quantity);
            double finalTotal = preDiscountTotal;

            if(preDiscountTotal >= DiscountThreshold)
            {
                discountAmount = (preDiscountTotal-DiscountThreshold) * Discount/100;
                finalTotal -= discountAmount;
            }

             

            Console.WriteLine("\nItems Ordered:");
            Console.WriteLine("");
            Console.WriteLine(this.ToString());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Pre-Discount Total: ${preDiscountTotal:F2}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Discount Applied: ${discountAmount:F2}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Final Total: ${finalTotal:F2}");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("===================================================");

            Console.ResetColor();
        }

        public override string ToString()
        {
            var menuString = "";
            if (FoodItems != null && FoodItems.Count > 0)
            {
                int index = 1;
                foreach (var food in FoodItems)
                {
                    menuString += $"{index}.- {food.Name, -10}: {food.Description, -30} (${food.Price, 6:F2}) - Quantity:{food.Quantity, 6:F2}\n";
                    index++;
                }
            }
            else
            {
                menuString += "No food items available.\n";
            }
            return menuString;
        }
    }
}
