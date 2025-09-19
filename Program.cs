using LinqTask.Data;
using LinqTask.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LinqTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext db = new();

            #region 1 - List all customers' first and last names along with their email addresses.

            //var customers = db.Customers;
            //foreach (var customer in customers)
            //{
            //    Console.WriteLine($"{customer.FirstName} {customer.LastName} - {customer.Email}");
            //}
            #endregion


            #region 2 - Retrieve all orders processed by a specific staff member(e.g., staff_id = 3). 


            //var ordersByStaff = db.Orders.Where(o => o.StaffId == 3);
            //foreach (var order in ordersByStaff)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Date: {order.OrderDate}");
            //}
            #endregion


            #region 3 - Get all products that belong to a category named "Mountain Bikes".

            //var ProductByCategory = db.Products.Where(p => p.Category.CategoryName == "Mountain Bikes");
            //foreach (var item in ProductByCategory)
            //{
            //    Console.WriteLine($"Product Name = {item.ProductName} , Product Id = {item.ProductId}");
            //}
            #endregion


            #region 4 - Count the total number of orders per store.

            //var ordersPerStore = db.Stores.Select(s => new
            //{
            //    storeId = s.StoreId,
            //    storeName = s.StoreName,
            //    orderCount = s.Orders.Count()
            //});

            //foreach (var store in ordersPerStore)
            //{
            //    Console.WriteLine($"Store ID: {store.storeId}, Store Name: {store.storeName}, " +
            //        $"Total Orders: {store.orderCount}");
            //}
            #endregion


            #region 5 - List all orders that have not been shipped yet(shipped_date is null). 


            //var OrdersNotShipped = db.Orders.Where(o => o.ShippedDate == null).Select(o => new
            //{
            //    o.OrderId,
            //    o.OrderDate,
            //    o.RequiredDate,
            //    o.ShippedDate
            //});

            //foreach (var order in OrdersNotShipped)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderId}, Order Date: {order.OrderDate}, " +
            //        $"Required Date: {order.RequiredDate}, Shipped Date: {order.ShippedDate}");
            //}
            #endregion


            #region 6 - Display each customer’s full name and the number of orders they have placed.


            //var customerOrdersCount = db.Customers.Select(c => new
            //{
            //    FullName = c.FirstName + " " + c.LastName,
            //    OrderCount = c.Orders.Count()
            //});

            //foreach (var customer in customerOrdersCount)
            //{
            //    Console.WriteLine($"Customer: {customer.FullName}, Number of Orders: {customer.OrderCount}");
            //}
            #endregion


            #region 7- List all products that have never been ordered (not found in order_items). 

            //var productsNeverOrdered = db.Products.Where(p => !p.OrderItems.Any()).Select(p => new
            //{
            //    ProductName = p.ProductName,
            //    ProductId = p.ProductId
            //});

            //foreach (var product in productsNeverOrdered)
            //{
            //    Console.WriteLine($"Product Name: {product.ProductName}, Product ID: {product.ProductId}");
            //}

            #endregion


            #region 8- Display products that have a quantity of less than 5 in any store stock. 

            //var ProductsLessThan5 = db.Products.Where(p => p.Stocks.Sum(s => s.quantity) < 5).Select(p=> new
            //{
            //    p.ProductName,
            //    p.ProductId,
            //});
            //foreach (var item in ProductsLessThan5)
            //{
            //    Console.WriteLine($"Product Name: {item.ProductName} , Product Id = {item.ProductId}");
            //}
            #endregion


            #region  9 - Retrieve the first product from the products table.

            //var FirstProduct = db.Products.FirstOrDefault();
            //if (FirstProduct != null)
            //{
            //    Console.WriteLine($"First Product Name: {FirstProduct.ProductName}, Product ID: {FirstProduct.ProductId}");
            //}
            //else
            //{
            //    Console.WriteLine("No products found.");
            //}
            #endregion


            #region 10- Retrieve all products from the products table with a certain model year. 

            //var ProductsByModelYear = db.Products.Where(p => p.ModelYear == 2020).Select(p => new
            //{
            //    p.ProductName,
            //    p.ModelYear,
            //    p.ProductId
            //});

            //foreach (var item in ProductsByModelYear)
            //{
            //    Console.WriteLine($"Product Name: {item.ProductName} , Model Year = {item.ModelYear} , Product Id = {item.ProductId}");
            //}

            #endregion


            #region 11- Display each product with the number of times it was ordered.

            //var ProductsOrderedCount = db.Products.Select(p => new
            //{
            //    p.ProductName,
            //    p.ProductId,
            //    OrderCount = p.OrderItems.Count()
            //});

            //foreach (var item in ProductsOrderedCount)
            //{
            //    Console.WriteLine($"Product Name: {item.ProductName} , Product Id = {item.ProductId} , Ordered Count = {item.OrderCount}");
            //}




            #endregion


            #region 12- Count the number of products in a specific category. 

            //var ProductsInCategory = db.Products.Where(p => p.Category.CategoryName == "Mountain Bikes").Select(p => new
            //{
            //    p.ProductName,
            //    p.ProductId,
            //    p.Category.CategoryName,
            //    ProductCount = p.Category.Products.Count()
            //});
            //foreach (var item in ProductsInCategory)
            //{
            //    Console.WriteLine($"Product Name = {item.ProductName} , Product Id = {item.ProductId} ," +
            //        $" Category Name = {item.CategoryName} , Product Count = {item.ProductCount}");
            //}
            #endregion


            #region 13- Calculate the average list price of products. 

            //var AverageListPrice = db.Products.Average(p => p.ListPrice);
            //Console.WriteLine($"The Average Price = {AverageListPrice}");

            #endregion


            #region 14- Retrieve a specific product from the products table by ID. 

            //var ProductById = db.Products.FirstOrDefault(p => p.ProductId == 5);
            //Console.WriteLine($"The product with ID = {ProductById}");

            #endregion


            #region 15- List all products that were ordered with a quantity greater than 3 in any order. 

            //var ProductsOrderedMoreThan3 = db.Products.Where(p => p.OrderItems.Any(p => p.Quantity > 3)).Select(p => new
            //{
            //    productName = p.ProductName,
            //    productID = p.ProductId,
            //    orders = p.OrderItems.Where(oi => oi.Quantity > 3).Select(p => new
            //    {
            //        orderID = p.OrderId,
            //        orderQuantity = p.Quantity

            //    })
            //});
            //Console.WriteLine($"Count = {ProductsOrderedMoreThan3.Count()}");

            //foreach (var product in ProductsOrderedMoreThan3)
            //{
            //    Console.WriteLine($"Product: {product.productName} (ID: {product.productID})");
            //    foreach (var order in product.orders)
            //    {
            //        Console.WriteLine($"OrderId: {order.orderID} , Quantity: {order.orderQuantity}");
            //    }
            //}

            #endregion


            #region 16- Display each staff member’s name and how many orders they processed. 

            //var StaffOrdersCount = db.Staffs.Select(s => new
            //{
            //    staffName = s.FirstName + " " + s.LastName,
            //    orderCount = s.Orders.Count()
            //});

            //foreach(var staff in StaffOrdersCount)
            //{
            //    Console.WriteLine($"Staff Name = {staff.staffName} , Orders Count = {staff.orderCount}");
            //}

            #endregion


            #region 17- List active staff members only (active = true) along with their phone numbers. 

            //var ActiveStaff = db.Staffs.Where(s => s.Active == 1).Select(s => new
            //{
            //    staffName = s.FirstName + " " + s.LastName,
            //    staffPhone = s.Phone
            //});
            //foreach (var staff in ActiveStaff)
            //{
            //    Console.WriteLine($"Staff Name = {staff.staffName} , Phone = {staff.staffPhone}");
            //}


            #endregion


            #region 18- List all products with their brand name and category name. 


            //var ProductsWithBrandAndCategory = db.Products.Select(p => new
            //{
            //    productName = p.ProductName,
            //    productID = p.ProductId,
            //    BrandName = p.Brand.BrandName,
            //    CategoryName = p.Category.CategoryName
            //});
            //foreach (var product in ProductsWithBrandAndCategory)
            //{
            //    Console.WriteLine($"Product: {product.productName} (ID: {product.productID})" +
            //        $" , Brand Name = {product.BrandName} , Category Name = {product.CategoryName}");
            //}

            #endregion


            #region 19- Retrieve orders that are completed. 
            //var OrdersCompleted = db.Orders.Where(o => o.OrderStatus == 1).Select(o => new
            //{
            //    o.OrderId,
            //    o.OrderDate,
            //    o.RequiredDate,
            //    o.ShippedDate,
            //    o.OrderStatus
            //});
            //foreach (var order in OrdersCompleted)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderId}, Order Date: {order.OrderDate}, " +
            //        $"Required Date: {order.RequiredDate}, Shipped Date: {order.ShippedDate}," +
            //        $" Order Status: {order.OrderStatus}");
            //}
            #endregion


            #region 20- List each product with the total quantity sold (sum of quantity from order_items). 

            //var ProductsTotalQuantitySold = db.Products.Select(p => new
            //{
            //    productName = p.ProductName,
            //    productID = p.ProductId,
            //    TotalQuantitySold = p.OrderItems.Sum(oi => oi.Quantity)
            //});
            //foreach (var product in ProductsTotalQuantitySold)
            //{
            //    Console.WriteLine($"Product: {product.productName} (ID: {product.productID})" +
            //        $" , Total Quantity Sold = {product.TotalQuantitySold}");
            //}

            #endregion






        }

    }
}

#region 


#endregion
