using Asset_Management_System;
using System;
using System.Globalization;
using System.Linq;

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
            }

            Console.WriteLine("Asset Type : {0}", Category);

            string Name;

            while (true)
            {
                Console.Write($"Enter {Category} Name: ");
                Name = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(Name))
                {
                    break;
                }

                Console.WriteLine("Name cannot be empty.");
            }

            int Serial;

            while (true)
            {
                Console.WriteLine($"Enter the Serial of the {Category}");

                if (!int.TryParse(Console.ReadLine(), out Serial))
                {
                    Console.WriteLine("Serial number must be numeric.");
                    continue;
                }

                if (Serial <= 0)
                {
                    Console.WriteLine("Invalid Serial. Please enter a value greater than 0.");
                    continue;
                }

                if (AssetOperations.Assets.Any(a => a.Serial == Serial))
                {
                    Console.WriteLine("Serial Number already exists.");
                    continue;
                }

                break;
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
                    Console.WriteLine($"Enter the Date of Publication of the {Category} (dd/MM/yyyy):");
                }
                else
                {
                    Console.WriteLine($"Enter the Date of Purchase of the {Category} (dd/MM/yyyy):");
                }

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out dop))
                {
                    Console.WriteLine("Invalid date. Please enter the date in dd/MM/yyyy format.");
                    continue;
                }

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
                Console.WriteLine($"Enter the Price of the {Category}");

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
                Console.WriteLine($"Enter the Quantity of the {Category}");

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

            int newId = AssetOperations.Assets.Count == 0
                ? 1
                : AssetOperations.Assets.Max(a => a.Id) + 1;

            AssetOperations.Assets.Add(new Asset
            {
                Id = newId,
                Category = Category,
                Name = Name,
                Serial = Serial,
                Author = Author,
                DOP = dop,
                Price = price,
                Quantity = Quantity
            });

            Console.WriteLine("\nAsset added successfully.\n");

            DisplayAsset.DisplayAllAsset(AssetOperations.Assets);
        }
    }
}
