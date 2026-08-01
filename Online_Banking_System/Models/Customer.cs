using System;
using System.Collections.Generic;

namespace Online_Banking_System.Models
{
    public class Customer
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public int ID { get; set; }
        public decimal Balance { get; set; } = 0;
        public bool checkallocated { get; set; }

        public List<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}
