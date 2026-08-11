using Data_Acess_Layer.Models;
using System;
using System.Collections.Generic;

namespace Data_Acess_Layer.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAllOrders();

        Order GetOrderById(int id);

        void AddOrder(Order order);

        void UpdateOrder(Order order);

        void DeleteOrder(int id);

 
        List<Order> GetOrdersBetweenDates(
            DateTime startDate,
            DateTime endDate);

        decimal GetTotalSales(
            DateTime startDate,
            DateTime endDate);

   
    }
}