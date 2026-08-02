using Asset_Management_System.Operations;
using System;

namespace Asset_Management_System.Menu
{
    internal class MainMenu
    {

        public static void Show()
        {
            bool running = true;


            while (running)
            {
                Console.WriteLine("\nEnter your Choice");
                Console.WriteLine("1. Add Asset");
                Console.WriteLine("2. Search Asset");
                Console.WriteLine("3. Update Asset");
                Console.WriteLine("4. Delete Asset");
                Console.WriteLine("5. Display All Assets");
                Console.WriteLine("6. Exit");


                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid Choice");
                    continue;
                }


                switch (choice)
                {
                    case 1:
                        AddAsset.addasset();
                        break;


                    case 2:
                        DisplayAsset.DisplaybyId(AssetOperations.Assets);
                        break;


                    case 3:
                        UpdateAsset.UpdatebyId(AssetOperations.Assets);
                        break;


                    case 4:
                        DeleteAsset.DeleteById(AssetOperations.Assets);
                        break;


                    case 5:
                        DisplayAsset.DisplayAllAsset(AssetOperations.Assets);
                        break;


                    case 6:
                        running = false;
                        Console.WriteLine("Logged out...");
                        break;


                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}