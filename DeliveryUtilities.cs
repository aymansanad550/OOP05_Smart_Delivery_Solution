using System;

namespace OOP03_Smart_Delivery_Solution
{
    // A static class: it only exists to group related helper methods together.
    // It cannot be instantiated (you can never write "new DeliveryUtilities()").
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintSystemTitle(string title, char symbol = '=')
        {
            Console.WriteLine();
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
            Console.WriteLine();
        }
    }
}
