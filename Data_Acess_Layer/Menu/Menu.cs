using Data_Acess_Layer.Constants;
using Data_Acess_Layer.Models;
using Data_Acess_Layer.Services;
using UnitOfWorkClass = Data_Acess_Layer.UnitOfWork.UnitOfWork;

using System;

namespace Data_Acess_Layer.Menu
{
    public class Menu
    {
        private readonly CustomerService customerService;
        private readonly OrderService orderService;
        private readonly ProductService productService;
        private readonly UnitOfWorkClass unitOfWork;

        public Menu()
        {
            unitOfWork = new UnitOfWorkClass();

            customerService = unitOfWork.Customers;
            orderService = unitOfWork.Orders;
            productService = unitOfWork.Products;
        }

        public void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine(AppConstants.MenuTitle);
                Console.WriteLine(AppConstants.MenuLine);

                Console.WriteLine(AppConstants.CustomerMenu);
                Console.WriteLine(AppConstants.OrderMenu);
                Console.WriteLine(AppConstants.ProductMenu);
                Console.WriteLine(AppConstants.ExitMenu);

                Console.Write(AppConstants.EnterChoice);

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine(AppConstants.InvalidChoice);
                    Console.WriteLine(AppConstants.PressAnyKey);
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        customerService.GetAllCustomers();
                        break;

                    case 2:
                        Console.Write(AppConstants.EnterCustomerId);
                        if (int.TryParse(Console.ReadLine(), out int custId))
                            customerService.GetCustomerById(custId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 3:
                        customerService.GetCustomersWithMostOrders();
                        break;

                    case 4:
                        Console.Write(AppConstants.EnterCustomerId);
                        if (int.TryParse(Console.ReadLine(), out int histCustId))
                            customerService.GetCustomerOrderHistory(histCustId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 5:
                        {
                            var customer = new Customer();

                            Console.Write(AppConstants.EnterCustomerName);
                            customer.CustomerName = Console.ReadLine();

                            Console.Write(AppConstants.EnterEmail);
                            customer.Email = Console.ReadLine();

                            Console.Write(AppConstants.EnterCity);
                            customer.City = Console.ReadLine();

                            customerService.AddCustomer(customer);
                        }
                        break;

                    case 6:
                        Console.Write(AppConstants.EnterCustomerId);
                        if (int.TryParse(Console.ReadLine(), out int updCustId))
                        {
                            var customer = new Customer { CustomerId = updCustId };

                            Console.Write(AppConstants.EnterCustomerName);
                            customer.CustomerName = Console.ReadLine();

                            Console.Write(AppConstants.EnterEmail);
                            customer.Email = Console.ReadLine();

                            Console.Write(AppConstants.EnterCity);
                            customer.City = Console.ReadLine();

                            customerService.UpdateCustomer(customer);
                        }
                        else
                        {
                            Console.WriteLine(AppConstants.InvalidId);
                        }
                        break;

                    case 7:
                        Console.Write(AppConstants.EnterCustomerId);
                        if (int.TryParse(Console.ReadLine(), out int delCustId))
                            customerService.DeleteCustomer(delCustId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 8:
                        orderService.GetAllOrders();
                        break;

                    case 9:
                        Console.Write(AppConstants.EnterOrderId);
                        if (int.TryParse(Console.ReadLine(), out int orderId))
                            orderService.GetOrderById(orderId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 10:
                        Console.Write(AppConstants.EnterStartDate);
                        if (DateTime.TryParse(Console.ReadLine(), out DateTime rangeStart))
                        {
                            Console.Write(AppConstants.EnterEndDate);
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime rangeEnd))
                                orderService.GetOrdersBetweenDates(rangeStart, rangeEnd);
                            else
                                Console.WriteLine(AppConstants.InvalidDate);
                        }
                        else
                        {
                            Console.WriteLine(AppConstants.InvalidDate);
                        }
                        break;

                    case 11:
                        Console.Write(AppConstants.EnterStartDate);
                        if (DateTime.TryParse(Console.ReadLine(), out DateTime salesStart))
                        {
                            Console.Write(AppConstants.EnterEndDate);
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime salesEnd))
                                orderService.GetTotalSales(salesStart, salesEnd);
                            else
                                Console.WriteLine(AppConstants.InvalidDate);
                        }
                        else
                        {
                            Console.WriteLine(AppConstants.InvalidDate);
                        }
                        break;

                    case 12:
                        {
                            var order = new Order();

                            Console.Write(AppConstants.EnterCustomerId);
                            if (!int.TryParse(Console.ReadLine(), out int addOrderCustId))
                            {
                                Console.WriteLine(AppConstants.InvalidId);
                                break;
                            }
                            order.CustomerId = addOrderCustId;
                            order.OrderDate = DateTime.Now;

                            Console.Write(AppConstants.EnterTotalAmount);
                            if (!decimal.TryParse(Console.ReadLine(), out decimal addAmount))
                            {
                                Console.WriteLine(AppConstants.InvalidInput);
                                break;
                            }
                            order.TotalAmount = addAmount;

                            orderService.AddOrder(order);
                        }
                        break;

                    case 13:
                        Console.Write(AppConstants.EnterOrderId);
                        if (int.TryParse(Console.ReadLine(), out int updOrderId))
                        {
                            var order = new Order { OrderId = updOrderId };

                            Console.Write(AppConstants.EnterCustomerId);
                            if (!int.TryParse(Console.ReadLine(), out int updOrderCustId))
                            {
                                Console.WriteLine(AppConstants.InvalidId);
                                break;
                            }
                            order.CustomerId = updOrderCustId;
                            order.OrderDate = DateTime.Now;

                            Console.Write(AppConstants.EnterTotalAmount);
                            if (!decimal.TryParse(Console.ReadLine(), out decimal updAmount))
                            {
                                Console.WriteLine(AppConstants.InvalidInput);
                                break;
                            }
                            order.TotalAmount = updAmount;

                            orderService.UpdateOrder(order);
                        }
                        else
                        {
                            Console.WriteLine(AppConstants.InvalidId);
                        }
                        break;

                    case 14:
                        Console.Write(AppConstants.EnterOrderId);
                        if (int.TryParse(Console.ReadLine(), out int delOrderId))
                            orderService.DeleteOrder(delOrderId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 15:
                        productService.GetAllProducts();
                        break;

                    case 16:
                        Console.Write(AppConstants.EnterProductId);
                        if (int.TryParse(Console.ReadLine(), out int prodId))
                            productService.GetProductById(prodId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 17:
                        Console.Write(AppConstants.EnterCategoryId);
                        if (int.TryParse(Console.ReadLine(), out int catId))
                            productService.GetProductsByCategory(catId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 18:
                        Console.WriteLine(AppConstants.InvalidChoice);
                        break;

                    case 19:
                        productService.GetSalesByCategory();
                        break;

                    case 20:
                        Console.Write(AppConstants.EnterStartDate);
                        if (DateTime.TryParse(Console.ReadLine(), out DateTime prodStart))
                        {
                            Console.Write(AppConstants.EnterEndDate);
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime prodEnd))
                                productService.GetProductsOrderedBetweenDates(prodStart, prodEnd);
                            else
                                Console.WriteLine(AppConstants.InvalidDate);
                        }
                        else
                        {
                            Console.WriteLine(AppConstants.InvalidDate);
                        }
                        break;

                    case 21:
                        {
                            var product = new Product();

                            Console.Write(AppConstants.EnterProductName);
                            product.ProductName = Console.ReadLine();

                            Console.Write(AppConstants.EnterPrice);
                            if (!decimal.TryParse(Console.ReadLine(), out decimal addPrice))
                            {
                                Console.WriteLine(AppConstants.InvalidInput);
                                break;
                            }
                            product.Price = addPrice;

                            Console.Write(AppConstants.EnterCategoryId);
                            if (!int.TryParse(Console.ReadLine(), out int addCatId))
                            {
                                Console.WriteLine(AppConstants.InvalidId);
                                break;
                            }
                            product.CategoryId = addCatId;

                            productService.AddProduct(product);
                        }
                        break;

                    case 22:
                        Console.Write(AppConstants.EnterProductId);
                        if (int.TryParse(Console.ReadLine(), out int updProdId))
                        {
                            var product = new Product { ProductId = updProdId };

                            Console.Write(AppConstants.EnterProductName);
                            product.ProductName = Console.ReadLine();

                            Console.Write(AppConstants.EnterPrice);
                            if (!decimal.TryParse(Console.ReadLine(), out decimal updPrice))
                            {
                                Console.WriteLine(AppConstants.InvalidInput);
                                break;
                            }
                            product.Price = updPrice;

                            Console.Write(AppConstants.EnterCategoryId);
                            if (!int.TryParse(Console.ReadLine(), out int updCatId))
                            {
                                Console.WriteLine(AppConstants.InvalidId);
                                break;
                            }
                            product.CategoryId = updCatId;

                            productService.UpdateProduct(product);
                        }
                        else
                        {
                            Console.WriteLine(AppConstants.InvalidId);
                        }
                        break;

                    case 23:
                        Console.Write(AppConstants.EnterProductId);
                        if (int.TryParse(Console.ReadLine(), out int delProdId))
                            productService.DeleteProduct(delProdId);
                        else
                            Console.WriteLine(AppConstants.InvalidId);
                        break;

                    case 0:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine(AppConstants.InvalidChoice);
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine(AppConstants.PressAnyKey);
                    Console.ReadKey();
                }
            }
        }
    }
}