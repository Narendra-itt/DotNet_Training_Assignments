
using System.Collections.Generic;

namespace Data_Acess_Layer.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}

