using Online_Banking_System.Models;
using System;
using System.Collections.Generic;

namespace Online_Banking_System.Services
{
    class StaffService
    {
        public static Staff StaffLogin(List<Staff> staffs)
        {
            Console.WriteLine("Hello Admin! Enter Your Name:");

            string staffName = Console.ReadLine();

            Console.WriteLine("Enter the Password:");
            string staffPassword = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(staffName) || string.IsNullOrWhiteSpace(staffPassword))
            {
                Console.WriteLine("Name and password cannot be empty");
                return null;
            }

            foreach (Staff s in staffs)
            {
                if (s.Name == staffName && s.Password == staffPassword)
                {
                    return s;
                }
            }

            Console.WriteLine("Invalid staff name or password");
            return null;
        }

    }
}