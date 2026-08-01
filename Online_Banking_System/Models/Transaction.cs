using System;

namespace Online_Banking_System.Models
{
    public class Transaction
    {
        public string Type { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
    }
}