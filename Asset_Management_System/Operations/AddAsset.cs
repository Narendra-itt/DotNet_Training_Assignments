using Asset_Management_System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asset_Management_System.Operations
{
    internal class AddAsset
    {

        public static void addasset()
        {
            int choice;

         
            while (true)
            {
                Console.WriteLine("Enter the Type of Asset");
                Console.WriteLine("1. Book");
                Console.WriteLine("2. Software License");
                Console.WriteLine("3. Hardware");
                Console.Write("Enter your choice: ");

                if (int.TryParse(Console.ReadLine(), out choice) &&
                    choice >= 1 && choice <= 3)
                {
                    break;
                }

                Console.WriteLine("Invalid choice. Please enter 1, 2 or 3.\n");
            }
            string Category = "";

            switch (choice)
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
            Console.WriteLine("Asset Type : {0}", Category);
           
            string Name;
            while (true)
            {
                Console.Write($"Enter {Category} Name: ");
                Name = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(Name))
                    break;

                Console.WriteLine("Name cannot be empty.");
            }




            int Serial;


            while (true)
            {
                Console.WriteLine("Enter the Serial of the {0}", Category);
               
                if (!int.TryParse(Console.ReadLine(), out Serial))
                {
                    Console.WriteLine("Serial number must be numeric.");
                    continue;
                }


                if (Serial > 0)
                {
                    break;
                }

                else if (AssetOperations.Assets.Any(a => a.Serial == Serial))
                {
                    Console.WriteLine("Serial Number already exists.");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Serial. Please enter a value greater than 0.");
                }
            }


            string Author;
            while (true)
            {
                Console.Write($"Enter Author/Manufacturer of {Category}: ");
                Author = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(Author))
                    break;

                Console.WriteLine("This field cannot be empty.");
            }

            DateTime dop;
            while (true)
            {
                if (Category == "Book")
                {
                    Console.WriteLine("Enter the Date of Publication of the {0}  (dd/MM/yyyy): ", Category);

                }
                else
                {
                    Console.WriteLine("Enter the Date of Purchage of the {0}  (dd/MM/yyyy): ", Category);
                }
                dop = DateTime.Parse(Console.ReadLine());
                if (dop > DateTime.Today)
                {
                    Console.WriteLine("Date cannot be in the future.");
                    continue;
                }
                break;
            }

            decimal price;

            while (true)
            {
                Console.WriteLine("Enter the Price of the {0}", Category);
                if (!decimal.TryParse(Console.ReadLine(), out price))
                {
                    Console.WriteLine("Enter a valid price.");
                    continue;
                }

                if (price <= 0)
                {
                    Console.WriteLine("Price must be greater than 0.");
                    continue;
                }

                break;
            }


            int Quantity;

            while (true)
            {
                Console.WriteLine("Enter the Quantity of the {0}", Category);
                if (!int.TryParse(Console.ReadLine(), out Quantity))
                {
                    Console.WriteLine("Quantity must be numeric.");
                    continue;
                }

                if (Quantity <= 0)
                {
                    Console.WriteLine("Quantity must be greater than 0.");
                    continue;
                }
                break;
            }

            AssetOperations.Assets.Add(new Asset
            {
                Id = AssetOperations.Assets.Count + 1,
                Category = Category,
                Name = Name,
                Serial = Serial,
                Author = Author,
                DOP = dop,
                Price = price,
                Quantity = Quantity
            });
            DisplayAsset.DisplayAllAsset(AssetOperations.Assets);

        }


    }
}
