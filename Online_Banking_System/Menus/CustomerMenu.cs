using System;

namespace Online_Banking_System.Menus
{
    class CustomerMenu
    {

        public static void Show()
        {
            Console.WriteLine("1. Balance Check");
            Console.WriteLine("2. Add Balance");
            Console.WriteLine("3. Withdraw Balance");
            Console.WriteLine("4. Transaction History");
            Console.WriteLine("5. Exit");
        }

    }
}