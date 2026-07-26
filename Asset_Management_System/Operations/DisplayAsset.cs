using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asset_Management_System.Operations
{
    internal class DisplayAsset
    {
        public static void DisplayAllAsset(List<Asset> Assets)
        {
            Console.WriteLine("==============================================================================================================");
            Console.WriteLine("{0,-5} {1,-20} {2,-25} {3,-12} {4,-20} {5,-15} {6,-10} {7,-10}",
                              "ID", "Category", "Name", "Serial No", "Author", "Date", "Price", "Quantity");
            Console.WriteLine("==============================================================================================================");
            if (Assets.Count == 0)
            {
                Console.WriteLine("No assets available.");
                return;
            }
            foreach (var asset in Assets)
            {
                Console.WriteLine("{0,-5} {1,-20} {2,-25} {3,-12} {4,-20} {5,-15} {6,-10} {7,-10}",
                                  asset.Id,
                                  asset.Category,
                                  asset.Name,
                                  asset.Serial,
                                  asset.Author,
                                  asset.DOP.ToString("dd/MM/yyyy"),
                                  asset.Price,
                                  asset.Quantity);
            }

            Console.WriteLine("==============================================================================================================");
        }


        public static void DisplaybyId(List<Asset> Assets)
        {
            Console.WriteLine("Welcome To the search Page of the Asset Management System");
            int id;

            while (true)
            {
                Console.Write("Enter the Id of the Asset you want to Search: ");

                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("Invalid input. Please enter a numeric Asset Id.");
                    continue;
                }

                if (id <= 0)
                {
                    Console.WriteLine("Asset Id must be greater than 0.");
                    continue;
                }

                break;
            }

            Asset asset = Assets.Find(a => a.Id == id);

            if (asset != null)
            {
                Console.WriteLine("==============================================================================================================");
                Console.WriteLine("{0,-5} {1,-20} {2,-25} {3,-12} {4,-20} {5,-15} {6,-10} {7,-10}",
                                  "ID", "Category", "Name", "Serial No", "Author", "Date", "Price", "Quantity");
                Console.WriteLine("==============================================================================================================");

                Console.WriteLine("{0,-5} {1,-20} {2,-25} {3,-12} {4,-20} {5,-15} {6,-10} {7,-10}",
                             asset.Id,
                             asset.Category,
                             asset.Name,
                             asset.Serial,
                             asset.Author,
                             asset.DOP.ToString("dd/MM/yyyy"),
                             asset.Price,
                             asset.Quantity);

            }
            else
            {
                Console.WriteLine("Asset not found.");
            }




        }


    }
}
