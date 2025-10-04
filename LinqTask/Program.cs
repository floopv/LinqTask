using LinqTask.Data;
using LinqTask.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace LinqTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BikeStoresContext context = new BikeStoresContext();
            // 1)Display all customers name and email
            var allCustomers = context.Customers;
            foreach (var customer in allCustomers)
            {
                Console.WriteLine($"Name : {customer.FirstName} {customer.LastName} , Email : {customer.Email}");
            }

            Console.WriteLine("==================================");

            // 2)retrieve all orders with staff id = 3
            var ordersWithStaffId3 = context.Orders.Where(o => o.StaffId == 3);
            foreach (var order in ordersWithStaffId3)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Staff ID: {order.StaffId}, Order Date: {order.OrderDate}");
            }

            Console.WriteLine("==================================");

            // 3)Display all products with category name = mountainBikes
            var mountainBikes = context.Products.Include(p => p.Category).
             Where(pc => pc.Category.CategoryName == "Mountain Bikes");

            foreach (var item in mountainBikes)
            {
                Console.WriteLine(
                    $"Product ID: {item.ProductId}, " +
                    $"Product Name: {item.ProductName}, " +
                    $"Category: {item.Category.CategoryName}");
            }

            Console.WriteLine("==================================");

            // 4)count total no of orders per store
            var noOfOrdersPerStore = context.Orders.
                 Include(o => o.Store)
                .GroupBy(o => o.StoreId)
                .Select(g => new
                {
                    StoreId = g.Key,
                    OrderCount = g.Count(),
                    StoreName = g.First().Store.StoreName
                });

            foreach (var store in noOfOrdersPerStore)
            {
                Console.WriteLine($"Store Name: {store.StoreName}, Total Orders: {store.OrderCount}");
            }

            Console.WriteLine("==================================");

            // 5)list all orders not shipped yet
            var ordersNotShippedYet = context.Orders.
             Where(o => o.ShippedDate == null);
            foreach (var order in ordersNotShippedYet)
            {
                Console.WriteLine(
                    $"Order ID: {order.OrderId}, " +
                    $"Order Date: {order.OrderDate}, " +
                    $"Shipped Date: {order.ShippedDate}");
            }

            Console.WriteLine("==================================");

            // 6)Display customer full name and no of orders placed

            var customerOrders = context.Customers
                .Include(c => c.Orders)
                .Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    OrderCount = c.Orders.Count
                });
            foreach (var customer in customerOrders)
            {
                Console.WriteLine($"Customer: {customer.FullName}, Orders Placed: {customer.OrderCount}");
            }

            Console.WriteLine("==================================");

            // 7)List all products havenot never been ordered (not found in order_items)
            var productsNeverOrdered = context.Products
                .Include(p => p.OrderItems)
                .Where(p => !p.OrderItems.Any());
            foreach (var product in productsNeverOrdered)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}");
            }

            Console.WriteLine("==================================");

            // 8)Display all products with quantity less than 5 in any store
            var productsWithLowStock = context.Stocks.
                Include(s => s.Product)
                .Where(s => s.Quantity < 5)
                .Select(s => new
                {
                    s.Product.ProductId,
                    s.Product.ProductName,
                    s.Quantity,
                    s.StoreId
                });
            foreach (var item in productsWithLowStock)
            {
                Console.WriteLine(
                    $"Product ID: {item.ProductId}, " +
                    $"Product Name: {item.ProductName}, " +
                    $"Quantity: {item.Quantity}, " +
                    $"Store ID: {item.StoreId}");
            }

            Console.WriteLine("==================================");

            // 9)retrieve first product in products table

            var firstProduct = context.Products.FirstOrDefault();
            Console.WriteLine($"First Product: {firstProduct?.ProductName} Product ID = {firstProduct?.ProductId}");

            Console.WriteLine("===================================");

            // 10)retrieve products with certain model year (e.g., 2016)
            int wantedModelYear = 2016;
            var productsWithCertainModelYear = context.Products.Where(p => p.ModelYear == wantedModelYear);
            foreach (var product in productsWithCertainModelYear)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}, Model Year: {product.ModelYear}");
            }

            Console.WriteLine("==================================");

            // 11) product with no of times ordered

            var productWithNoOfTimesOrdered = context.Products
                .Include(p => p.OrderItems)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    TimesOrdered = p.OrderItems.Count
                });
            foreach (var product in productWithNoOfTimesOrdered)
            {
                Console.WriteLine($"Product ID: {product.ProductId}," +
                    $" Product Name: {product.ProductName}, Times Ordered: {product.TimesOrdered}");
            }

            Console.WriteLine("==================================");

            // 12)list all categories with no of products in each category

            var noOfProductsInCategory = context.Products.Include(p => p.Category).
                GroupBy(p => p.Category.CategoryId).
                Select(g => new
                {
                    CategoryID = g.Key,
                    ProductCount = g.Count(),
                    CategoryName = g.First().Category.CategoryName
                });
            foreach (var product in noOfProductsInCategory)
            {
                Console.WriteLine($"Category Name : {product.CategoryName} , no Of Products = {product.ProductCount}");
            }

            Console.WriteLine("==================================");

            // 13)average list price of all products

            var productsAvgPrice = context.Products.Average(p => p.ListPrice);
            Console.WriteLine($"Average Price of all products = {productsAvgPrice}");

            Console.WriteLine("==================================");

            // 14)retrieve specific product with id (e.g., 200)

            int wantedId = 200;

            var specificProduct = context.Products.FirstOrDefault(p => p.ProductId == wantedId);
            Console.WriteLine($"Product ID : {specificProduct?.ProductId} , Product Name : {specificProduct?.ProductName} " +
                $", Product Price : {specificProduct?.ListPrice}");
            
            Console.WriteLine("==================================");

            // 15) list all products ordered with quantity greater than 3 in any order

            var productsOrderedWirhQuantityGreaterThan3 = context.Products
                .Include(p => p.OrderItems)
                .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3))
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName
                });

            foreach (var product in productsOrderedWirhQuantityGreaterThan3)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}");
            }

            Console.WriteLine("==================================");

            // 16) list staff member name and how many order processed

            var staffNameWithOrderesProcessed = context.Staffs.
                Include(o => o.Orders).
                GroupBy(s => s.StaffId).
                Select(g => new
                {
                    StaffID = g.Key,
                    NoOfOrdersProcessed = g.Count(),
                    StaffName = g.First().FirstName + " " + g.First().LastName
                });

            foreach (var staff in staffNameWithOrderesProcessed)
            {
                Console.WriteLine($"Staff Name : {staff.StaffName} , No Of Orders Processed = {staff.NoOfOrdersProcessed}");
            }

            Console.WriteLine("==================================");

            // 17) list active staffmembers with phone number

            var activeStaffMembersWithPhone = context.Staffs.
                Where(s => s.Active == 1).
                Select(s => new
                {
                    StaffName = s.FirstName + " " + s.LastName,
                    s.Phone
                });

            foreach (var staff in activeStaffMembersWithPhone)
            {
                Console.WriteLine($"Staff Name : {staff.StaffName} , Phone Number = {staff.Phone}");
            }

            Console.WriteLine("==================================");

            // 18) list all products with brand name and category name

            var productsWithBrandAndCategory = context.Products.
                Include(p => p.Brand).
                Include(p => p.Category).
                Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    BrandName = p.Brand.BrandName,
                    CategoryName = p.Category.CategoryName
                });

            foreach (var product in productsWithBrandAndCategory)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}, " +
                    $"Brand Name: {product.BrandName}, Category Name: {product.CategoryName}");
            }

            Console.WriteLine("==================================");

            // 19) list all orders completed

            var completedOrders = context.Orders.
                Where(o => o.OrderStatus == 4);
            foreach (var order in completedOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Order Status: {order.OrderStatus}, Order Date: {order.OrderDate}");
            }

            Console.WriteLine("==================================");

            // 20) list all products with quantity sold 
            var productsWithQuantitySold = context.Products.
                Include(p => p.OrderItems).
                Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    QuantitySold = p.OrderItems.Sum(oi => oi.Quantity)
                });

            foreach (var product in productsWithQuantitySold)
            {
                Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}, Quantity Sold: {product.QuantitySold}");
            }
        }


    }
}
