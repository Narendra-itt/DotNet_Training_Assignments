using Data_Acess_Layer.Constants;
using Data_Acess_Layer.Dbcontext;
using Data_Acess_Layer.Interfaces;
using Data_Acess_Layer.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace Data_Acess_Layer.Services
{
    public class CustomerService : ICustomerRepository
    {
        private readonly EcommerceContext _context;

        public CustomerService(EcommerceContext context)
        {
            _context = context;
        }

        public List<Customer> GetAllCustomers()
        {
            var customers = _context.Customers.ToList();

            if (!customers.Any())
            {
                Console.WriteLine(AppConstants.NoCustomersFound);
                return customers;
            }

            foreach (var customer in customers)
            {
                Console.WriteLine(
                    $"{customer.CustomerId} | {customer.CustomerName} | {customer.Email} | {customer.City}");
            }

            return customers;
        }

        public Customer GetCustomerById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return null;
            }

            var customer = _context.Customers.Find(id);

            if (customer == null)
            {
                Console.WriteLine(AppConstants.CustomerNotFound);
                return null;
            }

            Console.WriteLine(
                $"{customer.CustomerId} | {customer.CustomerName} | {customer.Email} | {customer.City}");

            return customer;
        }

        public List<object> GetCustomersWithMostOrders()
        {
            var customers = _context.Customers
                .Select(c => new
                {
                    CustomerId = c.CustomerId,
                    CustomerName = c.CustomerName,
                    OrderCount = _context.Orders
                        .Count(o => o.CustomerId == c.CustomerId)
                })
                .OrderByDescending(c => c.OrderCount)
                .ToList();

            if (!customers.Any())
            {
                Console.WriteLine(AppConstants.NoCustomersFound);
                return new List<object>();
            }

            foreach (var customer in customers)
            {
                Console.WriteLine(
                    $"{customer.CustomerId} | {customer.CustomerName} | Orders: {customer.OrderCount}");
            }

            return customers.Cast<object>().ToList();
        }

        public List<Order> GetCustomerOrderHistory(int customerId)
        {
            if (customerId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return new List<Order>();
            }

            var customer = _context.Customers.Find(customerId);

            if (customer == null)
            {
                Console.WriteLine(AppConstants.CustomerNotFound);
                return new List<Order>();
            }

            var orders = _context.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            if (!orders.Any())
            {
                Console.WriteLine(AppConstants.NoOrdersFound);
                return orders;
            }

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"{order.OrderId} | Customer: {order.CustomerId} | Date: {order.OrderDate:d} | Amount: {order.TotalAmount}");
            }

            return orders;
        }

        public void AddCustomer(Customer customer)
        {
            if (customer == null)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            try
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();

                Console.WriteLine(AppConstants.CustomerAdded);
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(AppConstants.InvalidInput);
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer == null)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            if (customer.CustomerId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return;
            }

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            var existingCustomer = _context.Customers.Find(customer.CustomerId);

            if (existingCustomer == null)
            {
                Console.WriteLine(AppConstants.CustomerNotFound);
                return;
            }

            existingCustomer.CustomerName = customer.CustomerName;
            existingCustomer.Email = customer.Email;
            existingCustomer.City = customer.City;

            try
            {
                _context.SaveChanges();
                Console.WriteLine(AppConstants.CustomerUpdated);
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(AppConstants.InvalidInput);
            }
        }

        public void DeleteCustomer(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return;
            }

            var customer = _context.Customers.Find(id);

            if (customer == null)
            {
                Console.WriteLine(AppConstants.CustomerNotFound);
                return;
            }

            var hasOrders = _context.Orders.Any(o => o.CustomerId == id);
            if (hasOrders)
            {
                Console.WriteLine(AppConstants.CustomerHasOrders);
                return;
            }

            try
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
                Console.WriteLine(AppConstants.CustomerDeleted);
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(AppConstants.InvalidInput);
            }
        }
    }
}