using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTest
{
    class Program
    {
        static void Main(string[] args)
        {
            NorthDataContext context = new NorthDataContext();
            //var products = from p in context.Products
            //               where p.UnitPrice > 50
            //               select p;

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.ProductID} {p.ProductName} : {p.UnitPrice}");
            //}

            ////////////////////////////

            //var avg = context.Products.Average(p => p.UnitPrice);

            //Console.WriteLine($"Average : {avg}");

            //var products = from p in context.Products
            //               where p.UnitPrice > avg
            //               select p;

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.ProductID} {p.ProductName} : {p.UnitPrice}");
            //}




            //var avg = context.Products.Average(p => p.UnitPrice);

            //Console.WriteLine($"Average : {avg}");

            //var products = from p in context.Products
            //               where p.UnitPrice > avg
            //               select new { Name = p.ProductName, Price = p.UnitPrice };

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.Name} {p.Price}");
            //}


            //var avg = context.Products.Average(p => p.UnitPrice);

            //Console.WriteLine($"Average : {avg}");

            //var products = from p in context.Products
            //               where p.UnitPrice > avg
            //               select new ProductModel{ Name = p.ProductName, Price = p.UnitPrice };

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.Name} {p.Price}");
            //}


            //var employees = from e in context.Employees
            //                where e.FirstName.Contains("a")
            //                orderby e.FirstName ascending
            //                select e;

            //foreach (var e in employees)
            //{
            //    Console.WriteLine($"{e.FirstName} - {e.LastName}");
            //}



            /* Orders
             * OrderId CustomerId  
             * 1        1
             * 2        1
             * 3        1
             * 4        2
             * 5        2
             * 6        2
             * 7        2
             */

            //var orders = from o in context.Orders
            //             orderby o.CustomerID
            //             group o by o.CustomerID into mygroup
            //             where mygroup.Count()>10
            //             select new { Id=mygroup.Key,TotalCount=mygroup.Count() };

            //foreach (var item in orders)
            //{
            //    Console.WriteLine($"{item.Id}    -   {item.TotalCount}");
            //}



            //var region = new Region
            //{
            //    RegionID = 133,
            //    RegionDescription = "Cenub"
            //};

            //context.Regions.InsertOnSubmit(region);
            //context.SubmitChanges();

            //var region = context.Regions.FirstOrDefault(r => r.RegionID == 133);
            //if (region != null)
            //{
            //    region.RegionDescription = "Shimal";
            //};

            //context.SubmitChanges();

            //var regions = from r in context.Regions
            //              select r;

            //foreach (var r in regions)
            //{
            //    Console.WriteLine($"{r.RegionID} - {r.RegionDescription}");
            //}




            //var region = context.Regions.FirstOrDefault(r => r.RegionID == 133);
            //if (region != null)
            //{
            //    context.Regions.DeleteOnSubmit(region);
            //    context.SubmitChanges();
            //}



            //var regions = from r in context.Regions
            //              select r;

            //foreach (var r in regions)
            //{
            //    Console.WriteLine($"{r.RegionID} - {r.RegionDescription}");
            //}

        }
    }

    public class ProductModel
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
    }
}