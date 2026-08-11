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
    public class OrderService : IOrderRepository
    {
        private readonly EcommerceContext _context;

        public OrderService(EcommerceContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            _context = context;
        }

        public List<Order> GetAllOrders()
        {
            var orders = _context.Orders.ToList();

            if (!orders.Any())
            {
                Console.WriteLine(AppConstants.NoOrdersFound);
                return orders;
            }

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"{order.OrderId} | Customer: {order.CustomerId} | " +
                    $"Date: {order.OrderDate:d} | Amount: {order.TotalAmount}");
            }

            return orders;
        }

        public Order GetOrderById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return null;
            }

            var order = _context.Orders.Find(id);

            if (order == null)
            {
                Console.WriteLine(AppConstants.OrderNotFound);
                return null;
            }

            Console.WriteLine(
                $"{order.OrderId} | Customer: {order.CustomerId} | " +
                $"Date: {order.OrderDate:d} | Amount: {order.TotalAmount}");

            return order;
        }

        public List<Order> GetOrdersBetweenDates(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate == DateTime.MinValue ||
                endDate == DateTime.MinValue)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return new List<Order>();
            }

            if (startDate > endDate)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return new List<Order>();
            }

            var orders = _context.Orders
                .Where(o =>
                    o.OrderDate >= startDate &&
                    o.OrderDate <= endDate)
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
                    $"{order.OrderId} | Customer: {order.CustomerId} | " +
                    $"Date: {order.OrderDate:d} | Amount: {order.TotalAmount}");
            }

            return orders;
        }

        public decimal GetTotalSales(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate == DateTime.MinValue ||
                endDate == DateTime.MinValue)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return 0;
            }

            if (startDate > endDate)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return 0;
            }

            var total = _context.Orders
                .Where(o =>
                    o.OrderDate >= startDate &&
                    o.OrderDate <= endDate)
                .Select(o => (decimal?)o.TotalAmount)
                .Sum() ?? 0;

            Console.WriteLine(
                $"{AppConstants.TotalSales}{total}");

            return total;
        }

        public void AddOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (!ValidateOrder(order))
                return;

            var customerExists = _context.Customers
                .Any(c => c.CustomerId == order.CustomerId);

            if (!customerExists)
            {
                Console.WriteLine(AppConstants.CustomerNotFound);
                return;
            }

            if (order.OrderId > 0)
            {
                var orderExists = _context.Orders
                    .Any(o => o.OrderId == order.OrderId);

                if (orderExists)
                {
                    Console.WriteLine(AppConstants.InvalidInput);
                    return;
                }
            }

            try
            {
                _context.Orders.Add(order);
                _context.SaveChanges();

                Console.WriteLine(AppConstants.OrderAdded);
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(AppConstants.InvalidInput);
            }
        }

        public void UpdateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.OrderId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            if (!ValidateOrder(order))
                return;

            var existingOrder = _context.Orders
                .Find(order.OrderId);

            if (existingOrder == null)
            {
                Console.WriteLine(AppConstants.OrderNotFound);
                return;
            }

            var customerExists = _context.Customers
                .Any(c => c.CustomerId == order.CustomerId);

            if (!customerExists)
            {
                Console.WriteLine(AppConstants.CustomerNotFound);
                return;
            }

            existingOrder.CustomerId = order.CustomerId;
            existingOrder.OrderDate = order.OrderDate;
            existingOrder.TotalAmount = order.TotalAmount;

            try
            {
                _context.SaveChanges();
                Console.WriteLine(AppConstants.OrderUpdated);
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(AppConstants.InvalidInput);
            }
        }

        public void DeleteOrder(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return;
            }

            var order = _context.Orders.Find(id);

            if (order == null)
            {
                Console.WriteLine(AppConstants.OrderNotFound);
                return;
            }

            try
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();

                Console.WriteLine(AppConstants.OrderDeleted);
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(AppConstants.InvalidInput);
            }
        }

        private bool ValidateOrder(Order order)
        {
            if (order.CustomerId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return false;
            }

            if (order.OrderDate == DateTime.MinValue)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return false;
            }

            if (order.OrderDate > DateTime.Now)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return false;
            }

            if (order.TotalAmount < 0)
            {
                Console.WriteLine(AppConstants.InvalidInput);
                return false;
            }

            return true;
        }
    }
}
