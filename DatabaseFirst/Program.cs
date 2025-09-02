using DatabaseFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using NorthwindDbContext context = new NorthwindDbContext();
            {
                #region DQL
                //string city_name = "London";
                //var result = context.Customers.FromSqlRaw("select * from Customers where City = {0}", city_name);
                //foreach (var item in result)
                //{
                //    Console.WriteLine($"{item.CustomerId} {item.CompanyName} {item.City}");
                //} 
                //int categoryId = 1;
                //var result2 = context.Products.FromSqlInterpolated($"select * from Products where CategoryID = {categoryId}");
                //foreach (var item in result2)
                //{
                //    Console.WriteLine(item.ProductName);
                //}
                #endregion

                #region DML
                //int productid = 1;
                //var result3 = context.Database.ExecuteSqlInterpolated($"update Products set ProductName= 'test' where ProductID = {productid}");
                //Console.WriteLine(result3); 
                #endregion
            }
        }
    }
}
