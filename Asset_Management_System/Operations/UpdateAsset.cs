using System;
using System.Collections.Generic;
using System.Linq;
using Asset_Management_System;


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

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid choice.");
                return;
            }
            bool updated = false;

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter the Type of the asset");
                    Console.WriteLine("1. Book");
                    Console.WriteLine("2. Software License");
                    Console.WriteLine("3. Hardware");

                    if (!int.TryParse(Console.ReadLine(), out int c))
                    {
                        Console.WriteLine("Invalid choice.");
                        break;
                    }

                    switch (c)
                    {
                        case 1:
                            asset.Category = "Book";
                            updated = true;
                            break;

                        case 2:
                            asset.Category = "Software License";
                            updated = true;
                            break;

                        case 3:
                            asset.Category = "Hardware";
                            updated = true;
                            break;

                        default:
                            Console.WriteLine("Enter Valid Choice");
                            break;
                    }
                    break;

                case 2:
                    Console.Write("Enter new Name: ");
                    string name = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        asset.Name = name;
                        updated = true;
                    }
                    else
                    {
                        Console.WriteLine("Name cannot be empty.");
                    }
                    break;

                case 3:
                    Console.Write("Enter new Serial: ");

                    if (!int.TryParse(Console.ReadLine(), out int serial))
                    {
                        Console.WriteLine("Serial number must be numeric.");
                        break;
                    }

                    if (serial <= 0)
                    {
                        Console.WriteLine("Serial Number cannot be zero or negative.");
                    }
                    else if (Assets.Any(a => a.Serial == serial && a.Id != asset.Id))
                    {
                        Console.WriteLine("Serial Number already exists.");
                    }
                    else
                    {
                        asset.Serial = serial;
                        updated = true;
                    }
                    break;

                case 4:
                    Console.Write("Enter new Author: ");
                    string author = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(author))
                    {
                        asset.Author = author;
                        updated = true;
                    }
                    else
                    {
                        Console.WriteLine("Author cannot be empty.");
                    }
                    break;

                case 5:
                    Console.Write("Enter new DOP (dd/MM/yyyy): ");

                    if (!DateTime.TryParseExact(
                        Console.ReadLine(),
                        "dd/MM/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime dop))
                    {
                        Console.WriteLine("Invalid date format.");
                    }
                    else if (dop > DateTime.Today)
                    {
                        Console.WriteLine("Date cannot be in the future.");
                    }
                    else
                    {
                        asset.DOP = dop;
                        updated = true;
                    }
                    break;

                case 6:
                    Console.Write("Enter new Quantity: ");

                    if (!int.TryParse(Console.ReadLine(), out int quantity))
                    {
                        Console.WriteLine("Quantity must be numeric.");
                    }
                    else if (quantity <= 0)
                    {
                        Console.WriteLine("Quantity cannot be zero or negative.");
                    }
                    else
                    {
                        asset.Quantity = quantity;
                        updated = true;
                    }
                    break;

                case 7:
                    Console.Write("Enter new Price: ");

                    if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                    {
                        Console.WriteLine("Price must be numeric.");
                    }
                    else if (price <= 0)
                    {
                        Console.WriteLine("Price cannot be zero or negative.");
                    }
                    else
                    {
                        asset.Price = price;
                        updated = true;
                    }
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }


            if (updated)
            {
                Console.WriteLine("Asset updated successfully.");
                DisplayAsset.DisplayAllAsset(Assets);
            }
            else
            {
                Console.WriteLine("No changes were made.");
            }


        }

    }
}
