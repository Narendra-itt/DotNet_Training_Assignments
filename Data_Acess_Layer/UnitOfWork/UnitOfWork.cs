using Data_Acess_Layer.Dbcontext;
using Data_Acess_Layer.Interfaces;
using Data_Acess_Layer.Services;

namespace Data_Acess_Layer.UnitOfWork
{
    public class UnitOfWork
    {
        private readonly EcommerceContext _context;

        public CustomerService Customers { get; }
        public OrderService Orders { get; }
        public ProductService Products { get; }

        public UnitOfWork()
        {
            _context = new EcommerceContext();

            Customers = new CustomerService(_context);
            Orders = new OrderService(_context);
            Products = new ProductService(_context);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
