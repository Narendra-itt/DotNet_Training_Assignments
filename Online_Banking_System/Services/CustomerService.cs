using Online_Banking_System.Models;
using System;
using System.Collections.Generic;

namespace Online_Banking_System.Services
{
    class CustomerService
    {

        public static Customer CustomerLogin(List<Customer> customers)
        {
            Console.WriteLine("Welcome User! Enter Your Customer ID:");

            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid Customer ID");
                return null;
            }

            Console.WriteLine("Enter the Password:");

            string customerPassword = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(customerPassword))
            {
                Console.WriteLine("Password cannot be empty");
                return null;
            }

            foreach (Customer c in customers)
            {
                if (c.ID == customerId &&
                    c.Password == customerPassword)
                {
                    return c;
                }
            }

            Console.WriteLine("Invalid Customer ID or Password");
            return null;
        }



        public static void CheckBalance(Customer c)
        {
            Console.WriteLine("Balance in Your Account is:");
            Console.WriteLine(c.Balance);
        }



        public static void AddBalance(Customer c)
        {
            Console.WriteLine("Enter Ammount you want to Add :");

            int addBalance = int.Parse(Console.ReadLine());

            if (addBalance <= 0)
            {
                Console.WriteLine("Amount Cannot be zero or Negative");
                return;
            }


            c.Balance += addBalance;


            c.Transactions.Add(new Transaction
            {
                Type = "Deposit",
                Amount = addBalance,
                Description = "Money added to account",
                Date = DateTime.Now
            });


            Console.WriteLine("You have Added :" + addBalance);
        }



        public static void Withdrawbalance(Customer c)
        {
            Console.WriteLine("Enter Amount you want to Withdraw:");

            if (!int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.WriteLine("Invalid Amount");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Amount Cannot be zero or Negative");
                return;
            }

            if (c.Balance < amount)
            {
                Console.WriteLine("Insufficient balance !!!");
                return;
            }

            c.Balance -= amount;

            c.Transactions.Add(new Transaction
            {
                Type = "Withdrawal",
                Amount = amount,
                Description = "Money withdrawn from account",
                Date = DateTime.Now
            });

            Console.WriteLine("You have Withdrawn : " + amount);
        }


        public static void ShowTransactionHistory(Customer c)
        {
            Console.WriteLine("Transaction History");

            foreach (Transaction t in c.Transactions)
            {
                Console.WriteLine("Date: " + t.Date.ToString("dd-MM-yyyy HH:mm"));
                Console.WriteLine("Type: " + t.Type);
                Console.WriteLine("Amount: " + t.Amount);
                Console.WriteLine("Description: " + t.Description);
                Console.WriteLine("------------------------");
            }
        }


    }
}