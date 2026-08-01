using System;
using System.Collections.Generic;
using Online_Banking_System.Models;
using Online_Banking_System.Services;
using Online_Banking_System.Menus;

namespace Online_Banking_System
{


    internal class Program
    {
        static List<Customer> customers = new List<Customer>();
        static void Main(string[] args)
        {
            List<Staff> staffs = new List<Staff>()
{
    new Staff
    {

        Name = "Narendra",
        Password = "staff123"
    }
};
            while (true)
            {
                Console.WriteLine("Are you a Staff or Customer");
                Console.WriteLine("Enter 1 for Staff, 2 for Customer and 3 for quit:");

                if (!int.TryParse(Console.ReadLine(), out int LoginChoice))
                {
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                    return;
                }

                if (LoginChoice == 1)
                {
                    Staff s = StaffService.StaffLogin(staffs);

                    if (s != null)
                    {
                        Console.WriteLine("Hello " + s.Name);
                        bool staffMenuExit = false;

                        while (!staffMenuExit)
                        {
                            StaffMenu.Show();

                            if (!int.TryParse(Console.ReadLine(), out int choice))
                            {
                                Console.WriteLine("Invalid choice. Please enter a valid number.");
                                continue;
                            }

                            switch (choice)
                            {
                                case 1:
                                    BankingService.AddCustomer(customers);
                                    break;

                                case 2:
                                    BankingService.CheckAllocation(customers);
                                    break;

                                case 3:
                                    BankingService.BalanceTransfer(customers);
                                    break;

                                case 4:
                                    Console.WriteLine("Logging out...");
                                    staffMenuExit = true;
                                    break;

                                default:
                                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                                    break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("You have entered the wrong name or password. Try again.");
                    }
                }
                else if (LoginChoice == 2)
                {
                    Customer LoggedCustomer = CustomerService.CustomerLogin(customers);


                    if (LoggedCustomer != null)
                    {
                        Console.WriteLine("Hello " + LoggedCustomer.Name);
                        bool customerExit = false;
                        while (!customerExit)
                        {
                            CustomerMenu.Show();
                            int choice = int.Parse(Console.ReadLine());
                            switch (choice)
                            {
                                case 1:
                                    CustomerService.CheckBalance(LoggedCustomer);
                                    break;
                                case 2:
                                    CustomerService.AddBalance(LoggedCustomer);
                                    break;
                                case 3:
                                    CustomerService.Withdrawbalance(LoggedCustomer);
                                    break;
                                case 4:
                                    CustomerService.ShowTransactionHistory(LoggedCustomer);
                                    break;

                                case 5:
                                    Console.WriteLine("Logging out...");
                                    customerExit = true;
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, 4 or 5");
                                    break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("You have Entered Wrong name or Password try again");
                    }

                }
                else if (LoginChoice == 3)
                {
                    break;
                }
            }
        }
    }
}