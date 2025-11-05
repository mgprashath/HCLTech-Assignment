using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockPriceNotifier
{
    public class Email
    {
        public void Subscribe(Stock stock)
        {
            stock.PriceChange += SendEmail;
        }

        public void Unsubscribe(Stock stock)
        {
            stock.PriceChange -= SendEmail;
        }

        public void SendEmail(object sender, PriceChangeEventArgs e)
        {
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine($"Email alert: {e.Name} price changed from {e.OldPrice:C} to {e.NewPrice:C}");
            Console.ResetColor();
        }
    }
}
