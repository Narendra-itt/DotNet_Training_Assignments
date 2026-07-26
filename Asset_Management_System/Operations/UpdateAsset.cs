using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asset_Management_System.Operations
{
    internal class UpdateAsset
    {
        public static void UpdatebyId(List<Asset> Assets)
        {
            Console.WriteLine("Welcome To the Update Page of the Asset Management System");
            Console.WriteLine("Enter the Id of the Asset you want to Update :");
            int id = int.Parse(Console.ReadLine());
            Asset asset = Assets.Find(a => a.Id == id);

            if (asset == null)
            {
                Console.WriteLine("Asset not found.");
                return;
            }

            Console.WriteLine("Enter the asset data you want to update:");
            Console.WriteLine("1. Category");
            Console.WriteLine("2. Name");
            Console.WriteLine("3. Serial");
            Console.WriteLine("4. Author");
            Console.WriteLine("5. DOP");
            Console.WriteLine("6. Quantity");
            Console.WriteLine("7. Price");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter the Type of the asset you want to add ");
                    Console.WriteLine("Enter Your choice ");
                    Console.WriteLine("Enter 1 for Books ");
                    Console.WriteLine("Enter 2 for Software License ");
                    Console.WriteLine("Enter 3 for Hardware ");
                    int c = int.Parse(Console.ReadLine());
                    string Category = "";

                    switch (c)
                    {
                        case 1:
                            Category = "Book";
                            break;
                        case 2:
                            Category = "Software License";
                            break;
                        case 3:
                            Category = "Hardware";
                            break;
                        default:
                            Console.WriteLine("Enter Valid Choice");
                            break;
                    }
                    asset.Category = Category;
                    break;

                case 2:
                    Console.Write("Enter new Name: ");
                    asset.Name = Console.ReadLine();
                    break;

                case 3:
                    Console.Write("Enter new Serial: ");
                    int Serial = int.Parse(Console.ReadLine());
                    if (Serial <= 0)
                    {
                        Console.WriteLine("Serial Number cannnot be negative or zero");
                    }
                    else
                    {
                        asset.Serial = Serial;
                    }
                    break;
                case 4:
                    Console.Write("Enter new Author: ");
                    asset.Author = Console.ReadLine();
                    break;

                case 5:
                    Console.Write("Enter new DOP: ");
                    asset.DOP = DateTime.Parse(Console.ReadLine());
                    break;

                case 6:
                    Console.Write("Enter new Quantity: ");
                    int Quantity = int.Parse(Console.ReadLine());
                    if (Quantity <= 0)
                    {
                        Console.WriteLine("Quantity of the Asset Cannot be Zero or Negative");
                    }
                    else
                    {

                        asset.Quantity = Quantity;
                    }
                    break;

                case 7:
                    Console.Write("Enter new Price: ");

                    decimal Price = decimal.Parse(Console.ReadLine());
                    if (Price <= 0)
                    {
                        Console.WriteLine("Price can not be Negative or Zero");
                    }
                    else
                    {
                        asset.Price = Price;
                    }
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }



            Console.WriteLine("Asset updated successfully.");

            DisplayAsset.DisplayAllAsset(Assets);

        }

    }
}
