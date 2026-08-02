using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asset_Management_System
{
    internal class Asset
    {
        public string Category { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Serial { get; set; }
        public string Author { get; set; }
        public DateTime DOP { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
