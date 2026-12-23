
using System.Xml.Linq;
using LINQ.DataSources;
using static System.Console;
using static LINQ.DataSources.Source;
namespace C_.Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            //var result = ProductList.Where(p => p.Category == "Seafood");
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Name = {item.ProductName}==> Price = {item.UnitPrice}");
            //}
            #endregion

            #region Q2
            //var product_Names = ProductList.Select(p => p.ProductName);
            //foreach (var item in product_Names)
            //{
            //    Console.WriteLine($"Name = {item}");
            //}
            #endregion

            #region Q3
            //var result = from p in ProductList
            //             orderby p.UnitPrice 
            //             select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Name = {item.ProductName}==> Price = {item.UnitPrice}");
            //}
            #endregion

            #region Q4
            //var result = ProductList.Where(p => p.UnitPrice>=10 && p.UnitPrice <= 30);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Name = {item.ProductName}==> Price = {item.UnitPrice}");
            //}
            #endregion

            #region Q5
            //var result = ProductList.Where(p => p.Category == "Spices & Condiments" && p.UnitsInStock > 0);
            //foreach (var item in result) { 

            //Console.WriteLine(item);

            //}
            #endregion

            #region Q6
            //var result = ProductList.Select(p => new
            //{
            //    name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});
            //foreach (var item in result)
            //{
            //    WriteLine($"Product Name: {item.name}, Price: {item.Price}, Stock Status: {item.StockStatus}");
            //}
            #endregion

            #region Q7
            //var result = ProductList.Select((p, index) => new
            //{
            //    Index = index + 1,
            //    Name = p.ProductName
            //});
            //foreach (var item in result)
            //{
            //    WriteLine($" {item.Index}, {item.Name}");
            //}
            #endregion

            #region Q8
            //var result = ProductList.OrderBy(p => p.Category).ThenBy(p=>p.UnitPrice);
            //foreach (var item in result)
            //{
            //    WriteLine($"Name: {item.ProductName}, Category: {item.Category}, Price: {item.UnitPrice} ");
            //}
            #endregion

            #region Q9
            //var result=from p in ProductList
            //           where p.Category=="Beverages"
            //           orderby p.UnitsInStock
            //           select p;
            //foreach (var item in result)
            //{
            //    WriteLine($"Name: {item.ProductName}, Stock: {item.UnitsInStock}");
            //}
            #endregion

            #region Q10
            //var result = from c in CustomerList
            //             from o in c.Orders
            //             where o.OrderDate.Year >= 1997
            //             select new
            //             {
            //                 ID = c.CustomerID,
            //                 OrderDate = o.OrderDate
            //             };
            //foreach (var item in result)
            //{
            //    WriteLine($"CustomerID: {item.ID},OrderDate: {item.OrderDate} ");
            //}
            #endregion

            #region Q11
            //var result = ProductList.Select((p,i) => new
            //{
            //    position=i+1,
            //    Name=p.ProductName
            //});
            //foreach (var item in result) {
            //    WriteLine($"position: {item.position}, Name: {item.Name}");
            //}
            #endregion

            #region Q12
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(A => A.Length).ThenBy(A=>StringComparer.OrdinalIgnoreCase);
            //foreach (String s in Arr)
            //{
            //    WriteLine(s);
            //}
            #endregion

            #region Q13
            //String[] digit = { "zero", "one", "tow", "three", "four", "five","six","seven", "eight", "nine" };
            //var result = digit.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            //foreach (var item in result)
            //{
            //    WriteLine(item);
            //}
            #endregion

        }
    }
}
