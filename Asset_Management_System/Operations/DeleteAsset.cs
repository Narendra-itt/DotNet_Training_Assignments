using Asset_Management_System;
using System;
using System.Collections.Generic;

namespace Asset_Management_System.Operations
{
    internal class DeleteAsset
    {
        public static void DeleteById(List<Asset> assets)
        {
            int id;

            while (true)
            {
                Console.Write("Enter the Id of the Asset you want to Delete: ");

                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("Invalid input. Please enter a numeric Asset Id.");
                    continue;
                }

                if (id <= 0)
                {
                    Console.WriteLine("Asset id must be greater than 0.");
                    continue;
                }

                break;
            }

            Asset asset = assets.Find(a => a.Id == id);

            if (asset != null)
            {
                assets.Remove(asset);
                Console.WriteLine("Asset Deleted Successfully.");
                DisplayAsset.DisplayAllAsset(assets);
            }
            else
            {
                Console.WriteLine("Asset with the given Id does not exist.");
            }
        }
    }
}