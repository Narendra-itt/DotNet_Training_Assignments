using System.Data.Entity;
using Data_Acess_Layer.Models;

namespace Data_Acess_Layer.Dbcontext
{
    public class EcommerceContext : DbContext
    {
        public EcommerceContext()
            : base("ECommerceConnection")
        {
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }
    }
}
