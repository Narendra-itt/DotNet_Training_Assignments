using Asset_Management_System;
using System;
using System.Collections.Generic;

namespace Asset_Management_System.Authentication
{
    internal class Login
    {
        private static List<AssetManager> Managers = new List<AssetManager>
        {
            new AssetManager
            {
                UserName = "Admin123",
                Password = "admin@123"
            }
        };


        public static bool Authenticate()
        {
            while (true)
            {
                Console.WriteLine("Welcome to Asset Management App");
                Console.WriteLine("Enter Your Login Details");

                Console.Write("Enter Username: ");
                string username = Console.ReadLine();

                Console.Write("Enter Password: ");
                string password = Console.ReadLine();


                foreach (AssetManager manager in Managers)
                {
                    if (manager.UserName == username &&
                       manager.Password == password)
                    {
                        Console.WriteLine("Login Successful");
                        return true;
                    }
                }

                Console.WriteLine("Invalid Username or Password");
            }
        }
    }
}