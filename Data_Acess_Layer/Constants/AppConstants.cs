using System;

namespace Data_Acess_Layer.Constants
{
    public static class AppConstants
    {
        public const string MenuTitle =
        "=====================================\n" +
        " E-COMMERCE MANAGEMENT SYSTEM\n" +
        "=====================================";

        public const string MenuLine =
            "-------------------------------------";

        public const string CustomerMenu =
            "\nCUSTOMER OPERATIONS\n" +
            "1. Get All Customers\n" +
            "2. Get Customer By Id\n" +
            "3. Get Customers With Most Orders\n" +
            "4. Get Customer Order History\n" +
            "5. Add Customer\n" +
            "6. Update Customer\n" +
            "7. Delete Customer";

        public const string OrderMenu =
            "\nORDER OPERATIONS\n" +
            "8. Get All Orders\n" +
            "9. Get Order By Id\n" +
            "10. Get Orders Between Dates\n" +
            "11. Get Total Sales\n" +
            "12. Add Order\n" +
            "13. Update Order\n" +
            "14. Delete Order";

        public const string ProductMenu =
            "\nPRODUCT OPERATIONS\n" +
            "15. Get All Products\n" +
            "16. Get Product By Id\n" +
            "17. Get Products By Category\n" +
            "18. Get Most Popular Products\n" +
            "19. Get Sales By Category\n" +
            "20. Get Products Ordered Between Dates\n" +
            "21. Add Product\n" +
            "22. Update Product\n" +
            "23. Delete Product";

        public const string ExitMenu =
            "\n0. Exit";

        public const string EnterChoice =
            "\nEnter your choice: ";

        public const string EnterCustomerId =
            "Enter Customer Id: ";

        public const string EnterOrderId =
            "Enter Order Id: ";

        public const string EnterProductId =
            "Enter Product Id: ";

        public const string EnterCategoryId =
            "Enter Category Id: ";

        public const string EnterProductName =
            "Enter Product Name: ";

        public const string EnterCity =
            "Enter City: ";

        public const string EnterStartDate =
            "Enter Start Date (yyyy-MM-dd): ";

        public const string EnterEndDate =
            "Enter End Date (yyyy-MM-dd): ";

        public const string EnterCustomerName =
            "Enter Customer Name: ";

        public const string EnterEmail =
            "Enter Email: ";

        public const string EnterPrice =
            "Enter Price: ";

        public const string EnterQuantity =
            "Enter Quantity: ";

        public const string EnterTotalAmount =
            "Enter Total Amount: ";

        public const string InvalidChoice =
            "Invalid Choice.";

        public const string InvalidId =
            "Invalid Id.";

        public const string InvalidDate =
            "Invalid Date. Please try again.";

        public const string InvalidDateRange =
            "Start Date Cannot Be Greater Than End Date.";

        public const string InvalidInput =
            "Invalid Input.";

        public const string InvalidProduct =
            "Invalid Product.";

        public const string InvalidProductName =
            "Invalid Product Name.";

        public const string InvalidProductPrice =
            "Product Price Must Be Greater Than 0.";

        public const string InvalidCategoryId =
            "Invalid Category Id.";

        public const string CustomerNotFound =
            "Customer Not Found.";

        public const string OrderNotFound =
            "Order Not Found.";

        public const string ProductNotFound =
            "Product Not Found.";

        public const string CategoryNotFound =
            "Category Not Found.";

        public const string NoCustomersFound =
            "No Customers Found.";

        public const string NoOrdersFound =
            "No Orders Found.";

        public const string NoProductsFound =
            "No Products Found.";

        public const string DuplicateProduct =
            "Product With This Name Already Exists.";

        public const string CustomerHasOrders =
            "Customer Cannot Be Deleted Because The Customer Has Existing Orders.";

        public const string ProductHasOrders =
            "Product Cannot Be Deleted Because The Product Has Existing Orders.";

        public const string CustomerAdded =
            "Customer Added Successfully.";

        public const string CustomerUpdated =
            "Customer Updated Successfully.";

        public const string CustomerDeleted =
            "Customer Deleted Successfully.";

        public const string OrderAdded =
            "Order Added Successfully.";

        public const string OrderUpdated =
            "Order Updated Successfully.";

        public const string OrderDeleted =
            "Order Deleted Successfully.";

        public const string ProductAdded =
            "Product Added Successfully.";

        public const string ProductUpdated =
            "Product Updated Successfully.";

        public const string ProductDeleted =
            "Product Deleted Successfully.";

        public const string PressAnyKey =
            "\nPress any key to continue...";

        public const string TotalSales =
            "Total Sales: ";
    }


}