using Online_Banking_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Online_Banking_System.Services
{
    internal class BankingService
    {
        public static void AddCustomer(List<Customer> customers)
        {
            Console.Write("Customer Id (ID should be unique): ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Customer ID");
                return;
            }

            if (customers.Any(c => c.ID == id))
            {
                Console.WriteLine("Customer ID already exists");
                return;
            }

            Console.Write("Customer Name: ");
            string cname = Console.ReadLine();

            Console.Write("Customer Password: ");
            string cpass = Console.ReadLine();

            Console.Write("Initial Balance: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal bal))
            {
                Console.WriteLine("Invalid Balance");
                return;
            }

            if (bal < 0)
            {
                Console.WriteLine("Initial balance cannot be negative");
                return;
            }

            customers.Add(new Customer
            {
                ID = id,
                Name = cname,
                Password = cpass,
                Balance = bal,
                checkallocated = false
            });

            Console.WriteLine("Customer Added Successfully");
        }

        public static void CheckAllocation(List<Customer> customers)
        {
            Console.WriteLine("You are on check allocation Page:");
            Console.WriteLine("Enter id of the customer:");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Customer Id");
                return;
            }

            bool found = false;

            foreach (Customer c in customers)
            {
                if (id == c.ID)
                {
                    found = true;

                    if (c.checkallocated)
                    {
                        Console.WriteLine("Check is already allocated for: " + c.Name);
                        return;
                    }

                    c.checkallocated = true;
                    Console.WriteLine("You have allocated check for: " + c.Name);
                    return;
                }
            }

            if (!found)
            {
                Console.WriteLine("There is no customer with this Id");
            }
        }



        public static void BalanceTransfer(List<Customer> customers)
        {
            Console.WriteLine("You are on Balance Transfer Page");

            Console.WriteLine("Enter the Id of the account you want to withdraw");
            if (!int.TryParse(Console.ReadLine(), out int senderAccount))
            {
                Console.WriteLine("Invalid Sender Account Id");
                return;
            }

            Console.WriteLine("Enter the Id of the account you want to Add");
            if (!int.TryParse(Console.ReadLine(), out int receiverAccount))
            {
                Console.WriteLine("Invalid Receiver Account Id");
                return;
            }

            Console.WriteLine("Enter the amount");
            if (!int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.WriteLine("Invalid Amount");
                return;
            }

            if (senderAccount == receiverAccount)
            {
                Console.WriteLine("You have entered the same account for sender and receiver");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Amount must be greater than zero");
                return;
            }

            Customer sender = null;
            Customer receiver = null;

            foreach (Customer c in customers)
            {
                if (c.ID == senderAccount)
                {
                    sender = c;
                }

                if (c.ID == receiverAccount)
                {
                    receiver = c;
                }
            }

            if (sender == null)
            {
                Console.WriteLine("Sender Account Not Found");
                return;
            }

            if (receiver == null)
            {
                Console.WriteLine("Receiver Account Not Found");
                return;
            }

            if (sender.Balance < amount)
            {
                Console.WriteLine("Insufficient Balance !!!");
                return;
            }

            sender.Balance -= amount;
            receiver.Balance += amount;

            sender.Transactions.Add(new Transaction
            {
                Type = "Transfer",
                Amount = amount,
                Description = "Money transferred to account ID: " + receiverAccount,
                Date = DateTime.Now
            });

            receiver.Transactions.Add(new Transaction
            {
                Type = "Transfer In",
                Amount = amount,
                Description = "Money received from account ID: " + senderAccount,
                Date = DateTime.Now
            });

            Console.WriteLine("You have transferred " + amount);
        }


    }
}
