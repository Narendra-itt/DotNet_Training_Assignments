using Data_Acess_Layer.Models;
using System.Collections.Generic;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public int Stock { get; set; }

    public virtual ProductCategory Category { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; }
}