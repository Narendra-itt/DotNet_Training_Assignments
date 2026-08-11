using Data_Acess_Layer.Models;
using System;
using System.Collections.Generic;

namespace Data_Acess_Layer.Interfaces
{
    public interface IProductRepository
    {
        
        List<Product> GetAllProducts();

        Product GetProductById(int id);

        void AddProduct(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(int id);

        
        List<Product> GetProductsByCategory(int categoryId);

        
        List<object> GetSalesByCategory();

       

        List<object> GetProductsOrderedBetweenDates(
            DateTime startDate,
            DateTime endDate);

      
    }
}