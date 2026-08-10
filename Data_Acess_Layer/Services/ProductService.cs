using Data_Acess_Layer.Constants;
using Data_Acess_Layer.Dbcontext;
using Data_Acess_Layer.Interfaces;
using Data_Acess_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Data_Acess_Layer.Services
{
    public class ProductService : IProductRepository
    {
        private readonly EcommerceContext _context;

        public ProductService(EcommerceContext context)
        {
            _context = context;
        }

        public List<Product> GetAllProducts()
        {
            var products = _context.Products
                                   .OrderBy(p => p.ProductId)
                                   .ToList();

            if (!products.Any())
            {
                Console.WriteLine(AppConstants.NoProductsFound);
                return products;
            }

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"{product.ProductId} | {product.ProductName} | {product.Price} | Category: {product.CategoryId}");
            }

            return products;
        }

        public Product GetProductById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return null;
            }

            var product = _context.Products.Find(id);

            if (product == null)
            {
                Console.WriteLine(AppConstants.ProductNotFound);
                return null;
            }

            Console.WriteLine(
                $"{product.ProductId} | {product.ProductName} | {product.Price} | Category: {product.CategoryId}");

            return product;
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            if (categoryId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return new List<Product>();
            }

            var products = _context.Products
                                   .Where(p => p.CategoryId == categoryId)
                                   .OrderBy(p => p.ProductId)
                                   .ToList();

            if (!products.Any())
            {
                Console.WriteLine(AppConstants.NoProductsFound);
                return products;
            }

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"{product.ProductId} | {product.ProductName} | {product.Price} | Category: {product.CategoryId}");
            }

            return products;
        }

        public List<object> GetSalesByCategory()
        {
            var sales = _context.OrderDetails
                .GroupBy(od => od.Product.CategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalSales = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToList();

            if (!sales.Any())
            {
                Console.WriteLine(AppConstants.NoProductsFound);
                return new List<object>();
            }

            foreach (var sale in sales)
            {
                Console.WriteLine(
                    $"Category: {sale.CategoryId} | Qty: {sale.TotalQuantity} | Sales: {sale.TotalSales}");
            }

            return sales.Cast<object>().ToList();
        }

        public List<object> GetProductsOrderedBetweenDates(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate > endDate)
            {
                Console.WriteLine(AppConstants.InvalidDateRange);
                return new List<object>();
            }

            var results = _context.OrderDetails
                .Where(od =>
                    od.Order.OrderDate >= startDate &&
                    od.Order.OrderDate <= endDate)
                .Select(od => new
                {
                    ProductId = od.ProductId,
                    ProductName = od.Product.ProductName,
                    OrderId = od.OrderId,
                    OrderDate = od.Order.OrderDate,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    TotalPrice = od.Quantity * od.UnitPrice
                })
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            if (!results.Any())
            {
                Console.WriteLine(AppConstants.NoOrdersFound);
                return new List<object>();
            }

            foreach (var item in results)
            {
                Console.WriteLine(
                    $"{item.ProductId} | {item.ProductName} | Order: {item.OrderId} | Date: {item.OrderDate:d} | Qty: {item.Quantity} | Total: {item.TotalPrice}");
            }

            return results.Cast<object>().ToList();
        }

        public void AddProduct(Product product)
        {
            if (product == null)
            {
                Console.WriteLine(AppConstants.InvalidProduct);
                return;
            }

            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                Console.WriteLine(AppConstants.InvalidProductName);
                return;
            }

            product.ProductName = product.ProductName.Trim();

            if (product.ProductName.Length < 2)
            {
                Console.WriteLine(AppConstants.InvalidProductName);
                return;
            }

            if (product.ProductName.Length > 100)
            {
                Console.WriteLine(AppConstants.InvalidProductName);
                return;
            }

            if (product.Price <= 0)
            {
                Console.WriteLine(AppConstants.InvalidProductPrice);
                return;
            }

            if (product.CategoryId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidCategoryId);
                return;
            }



            var duplicateProduct = _context.Products
                .Any(p => p.ProductName.ToLower() == product.ProductName.ToLower());

            if (duplicateProduct)
            {
                Console.WriteLine(AppConstants.DuplicateProduct);
                return;
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            Console.WriteLine(AppConstants.ProductAdded);
        }

        public void UpdateProduct(Product product)
        {
            if (product == null)
            {
                Console.WriteLine(AppConstants.InvalidProduct);
                return;
            }

            if (product.ProductId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return;
            }

            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                Console.WriteLine(AppConstants.InvalidProductName);
                return;
            }

            product.ProductName = product.ProductName.Trim();

            if (product.ProductName.Length < 2 ||
                product.ProductName.Length > 100)
            {
                Console.WriteLine(AppConstants.InvalidProductName);
                return;
            }

            if (product.Price <= 0)
            {
                Console.WriteLine(AppConstants.InvalidProductPrice);
                return;
            }

            if (product.CategoryId <= 0)
            {
                Console.WriteLine(AppConstants.InvalidCategoryId);
                return;
            }

            var existingProduct =
                _context.Products.Find(product.ProductId);

            if (existingProduct == null)
            {
                Console.WriteLine(AppConstants.ProductNotFound);
                return;
            }


            var duplicateProduct = _context.Products
                .Any(p =>
                    p.ProductId != product.ProductId &&
                    p.ProductName.ToLower() == product.ProductName.ToLower());

            if (duplicateProduct)
            {
                Console.WriteLine(AppConstants.DuplicateProduct);
                return;
            }

            existingProduct.ProductName = product.ProductName;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;

            _context.SaveChanges();

            Console.WriteLine(AppConstants.ProductUpdated);
        }

        public void DeleteProduct(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine(AppConstants.InvalidId);
                return;
            }

            var product = _context.Products.Find(id);

            if (product == null)
            {
                Console.WriteLine(AppConstants.ProductNotFound);
                return;
            }

            var hasOrderDetails = _context.OrderDetails
                                          .Any(od => od.ProductId == id);

            if (hasOrderDetails)
            {
                Console.WriteLine(AppConstants.ProductHasOrders);
                return;
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            Console.WriteLine(AppConstants.ProductDeleted);
        }
    }


}