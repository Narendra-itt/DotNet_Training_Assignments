using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Online_Banking_System
{


    internal class Program
    {
        static List<Customer> customers = new List<Customer>();

        //  classes stores  login information
        class staff
        {
            public string Name { get; set; }
            public string Password { get; set; }

        }

        class Customer
        {
            public String Name { get; set; }
            public String Password { get; set; }
            public int ID { get; set; }
            public double Balance { get; set; } = 0;
            public bool checkallocated { get; set; }
        }
        // Method to add a new customer account
        static void AddCustomer()
        {
            Console.Write("Customer Id (ID should be unique): ");
            int id = int.Parse(Console.ReadLine());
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
            double bal = double.Parse(Console.ReadLine());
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
        // Handles staff login authentication
        static staff StaffLogin(List<staff> staffs)
        {
            Console.WriteLine(" Hello Admin ! Enter Your Name :");
            string staffName = Console.ReadLine();
            Console.WriteLine("Enter the Password :");
            string staffPassword = Console.ReadLine();
            foreach (staff s in staffs)
            {
                if (s.Name == staffName && s.Password == staffPassword)
                {
                    return s;
                }
            }
            return null;
        }

        static void StaffMenu()
        {



            Console.WriteLine("What do you want to do :");
            Console.WriteLine("1. add customer");
            Console.WriteLine("2. check allocation");
            Console.WriteLine("3. Balance Transfer");
            Console.WriteLine("4. quit");
            Console.WriteLine("Enter your command(1,2,3 , 4)");

        }
        // Allocates check facility to a customer
        static void CheckAllocation(List<Customer> customers)
        {
            Console.WriteLine("You are on check allocation Page : ");
            Console.WriteLine("Enter id of the customer : ");
            int id = int.Parse(Console.ReadLine());
            bool found = false;
            // Search customer using ID
            foreach (Customer c in customers)
            {
                if (id == c.ID)
                {
                    c.checkallocated = true;
                    Console.WriteLine("You have allocated check for :" + c.Name);
                    found = true;
                    break;

                }
            }
            if (!found)
            {
                Console.WriteLine("There is no customer with this Id");
            }

        }

        static void BalanceTransfer(List<Customer> customers)
        {

            Console.WriteLine("You are on Balance Transfer Page");
            Console.WriteLine("Enter the Id of the account you want to withdraw");
            int SenderAccount = int.Parse(Console.ReadLine());


            Console.WriteLine("Enter the Id of the account you want to Add");
            int ReceiverAccount = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the ammount");
            int amount = int.Parse(Console.ReadLine());
            bool senderFound = false;
            bool receiverFound = false;
            if (SenderAccount == ReceiverAccount)
            {
                Console.WriteLine("You have entered same account for sender and receiver");

            }
            else if (amount <= 0)
            {
                Console.WriteLine("You have entered Negative  amount");

            }
            else
            {
                bool senderHasBalance = false;

                // Find sender and deduct balance
                foreach (Customer c in customers)
                {
                    if (c.ID == SenderAccount)
                    {
                        senderFound = true;
                        if (c.Balance >= amount)
                        {
                            c.Balance -= amount;
                            senderHasBalance = true;
                        }
                        else
                        {
                            Console.WriteLine("Insufficient Balance !!!");
                        }
                    }

                }
                if (senderFound && senderHasBalance)
                {
                    foreach (Customer c in customers)
                    {
                        if (c.ID == ReceiverAccount)

                        {
                            receiverFound = true;
                            c.Balance += amount;
                        }

                    }

                }

                if (!senderFound)
                {
                    Console.WriteLine("Sender Account Not Found");
                }
                else if (!receiverFound)
                {
                    Console.WriteLine("Receiver Account Not Found");
                }
                else
                {

                    Console.WriteLine("You have transfered " + amount);
                }
            }

        }

        // Handles customer login
        static Customer CustomerLogin(List<Customer> customers)
        {
            Console.WriteLine(" Welcome User ! Enter Your Name :");
            string CustomerName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                Console.WriteLine("You have not entered Customer Name");
            }

            Console.WriteLine("Enter the Password :");
            string CustomerPassword = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(CustomerPassword))
            {
                Console.WriteLine("You have not Entered Password");
            }
            foreach (Customer c in customers)
            {
                if (c.Name == CustomerName && c.Password == CustomerPassword)
                {
                    return c;
                }
            }
            return null;
        }

        static void CustomerMenu()
        {
            Console.WriteLine("What You want to do Today!");
            Console.WriteLine("Enter 1 for Balance Check");
            Console.WriteLine("Enter 2 for add Balance");

            Console.WriteLine("Enter 3 for Withdrow Balance");
            Console.WriteLine("Enter 4 for Exit to main menu");
        }


        // Shows current account balance
        static void CheckBalance(Customer c)
        {
            Console.WriteLine("Balance in Your Account is:");
            Console.WriteLine(c.Balance);
        }
        // Adds money to customer account
        static void AddBalance(Customer c)
        {
            Console.WriteLine("Enter Ammount you want to Add :");
            int addBalance = int.Parse(Console.ReadLine());
            if (addBalance <= 0)
            {
                Console.WriteLine("Amount Cannot be zero or Negative");
                return;

            }
            c.Balance += addBalance;
            Console.WriteLine("You have Added :" + addBalance);
            Console.WriteLine("New Updated Balance :" + c.Balance);
            Console.WriteLine(c.Balance);
        }

        static void Withdrawbalance(Customer c)
        {
            Console.WriteLine("Enter Ammount you want to Withdraw :");
            int WithdrawBalance = int.Parse(Console.ReadLine());
            if (WithdrawBalance <= 0)
            {
                Console.WriteLine("Amount Cannot be zero or Negative");
                return;

            }
            else if (c.Balance < WithdrawBalance)
            {
                Console.WriteLine("Insufficient balance !!!");
            }
            else
            {
                c.Balance -= WithdrawBalance;
                Console.WriteLine("You have Added :" + WithdrawBalance);
                Console.WriteLine("New Updated Balance :" + c.Balance);
                Console.WriteLine(c.Balance);
            }
        }



        static void Main(string[] args)
        {

            // default staff account

            List<staff> staffs = new List<staff>()
{
    new staff
    {

        Name = "Narendra",
        Password = "staff123"
    }
};
            while (true)
            {
                Console.WriteLine("Are you a Staff or Customer");
                Console.WriteLine("Enter 1 for Staff  2 For Customer and 3 for quit : ");
                int LoginChoice = int.Parse(Console.ReadLine());


                if (LoginChoice == 1)
                {

                    staff LoggedStaff = StaffLogin(staffs);

                    if (LoggedStaff != null)
                    {
                        Console.WriteLine("Hello " + LoggedStaff.Name);
                        bool staffMenuexit = false;

                        while (!staffMenuexit)
                        {
                            StaffMenu();
                            int choice = int.Parse(Console.ReadLine());
                            switch (choice)
                            {
                                case 1:
                                    AddCustomer();
                                    break;
                                case 2:
                                    CheckAllocation(customers);
                                    break;
                                case 3:
                                    BalanceTransfer(customers);
                                    break;
                                case 4:
                                    Console.WriteLine("Logging out...");
                                    staffMenuexit = true;
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                                    break;

                            }

                        }
                    }


                }

                else if (LoginChoice == 2)
                {
                    Customer LoggedCustomer = CustomerLogin(customers);


                    if (LoggedCustomer != null)
                    {
                        Console.WriteLine("Hello " + LoggedCustomer.Name);
                        bool customerExit = false;
                        while (!customerExit)
                        {
                            CustomerMenu();
                            int choice = int.Parse(Console.ReadLine());
                            switch (choice)
                            {
                                case 1:
                                    CheckBalance(LoggedCustomer);
                                    break;
                                case 2:
                                    AddBalance(LoggedCustomer);
                                    break;
                                case 3:
                                    Withdrawbalance(LoggedCustomer);
                                    break;
                                case 4:
                                    Console.WriteLine("Logging out...");
                                    customerExit = true;
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                                    break;

                            }

                        }
                    }
                    else
                    {
                        Console.WriteLine("You have Entered Wrong name or Passwordd try again");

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

