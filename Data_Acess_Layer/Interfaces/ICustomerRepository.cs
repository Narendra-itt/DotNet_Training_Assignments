using Data_Acess_Layer.Models;
using System.Collections.Generic;

namespace Data_Acess_Layer.Interfaces
{
    public interface ICustomerRepository
    {
       
        List<Customer> GetAllCustomers();

        Customer GetCustomerById(int id);

        List<object> GetCustomersWithMostOrders();


        List<Order> GetCustomerOrderHistory(int customerId);

        void AddCustomer(Customer customer);

        void UpdateCustomer(Customer customer);

        void DeleteCustomer(int id);
    }
}
