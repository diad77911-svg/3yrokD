using System;

namespace Module3Part2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Завдання 1: Веб-сайт");
            Website site = new Website();
            site.InputData();
            Console.WriteLine("\n" + site.ToString());

            Console.WriteLine("\nЗавдання 2: Журнал");
            Magazine magazine = new Magazine();
            magazine.InputData();
            Console.WriteLine("\n" + magazine.ToString());

            Console.WriteLine("\nЗавдання 3: Магазин");
            Shop shop = new Shop();
            shop.InputData();
            Console.WriteLine("\n" + shop.ToString());

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}