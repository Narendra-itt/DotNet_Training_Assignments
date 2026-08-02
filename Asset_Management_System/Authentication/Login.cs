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
            int attempts = 3;

            while (attempts > 0)
            {
                Console.WriteLine("Welcome to Asset Management App");
                Console.WriteLine("Enter Your Login Details");

                Console.Write("Enter Username: ");
                string username = Console.ReadLine();

                if (username == "0")
                {
                    return false;
                }

                Console.Write("Enter Password: ");
                string password = Console.ReadLine();

                if (password == "0")
                {
                    return false;
                }

                foreach (AssetManager manager in Managers)
                {
                    if (manager.UserName == username &&
                        manager.Password == password)
                    {
                        Console.WriteLine("Login Successful");
                        return true;
                    }
                }

                attempts--;

                Console.WriteLine($"Invalid Username or Password. Attempts remaining: {attempts}");
            }

            Console.WriteLine("Too many failed login attempts.");
            return false;
        }
    }
}
