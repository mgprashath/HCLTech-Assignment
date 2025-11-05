namespace StockPriceNotifier
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Stock apple = new Stock("Apple", 190.00m);

            Email email = new Email();
            email.Subscribe(apple);

            SMS sms = new SMS();
            sms.Subscribe(apple);

            apple.UpdatePrice(200.00m);
            apple.UpdatePrice(250.00m);
            apple.UpdatePrice(250.00m);
            apple.UpdatePrice(210.00m);

            sms.Unsubscribe(apple);

            apple.UpdatePrice(210.00m);
            apple.UpdatePrice(250.00m);
            apple.UpdatePrice(250.00m);
            apple.UpdatePrice(210.00m);

            Console.WriteLine("\n------ Prohram closed --------");

        }

    }
}
