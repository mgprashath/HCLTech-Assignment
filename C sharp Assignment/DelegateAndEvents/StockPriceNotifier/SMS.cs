using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockPriceNotifier
{
    public class SMS
    {
        public void Subscribe(Stock stock)
        {
            stock.PriceChange += SendSMS;
        }

        public void Unsubscribe(Stock stock)
        {
            stock.PriceChange -= SendSMS;
        }

        public void SendSMS(object sender, PriceChangeEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"SMS alert: {e.Name} price changed from {e.OldPrice:C} to {e.NewPrice:C}");
            Console.ResetColor();
        }
    }
}
