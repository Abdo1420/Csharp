using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;
using static LINQ.DataSources.Source;
namespace C_.Basics
{
    public static class Questions
    {
        public static void Qustion_01()
        {
            var result = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            foreach (var item in result)
            {
                WriteLine(item);
            }
        }
        public static void Qustion_02()
        {
            var pageSize = 5;
            var pageNum = 2;
            var result = ProductList.Skip((pageNum - 1) * pageSize).Take(pageSize);
            foreach (var item in result)
            {
                WriteLine(item);
            }
        }
        public static void Qustion_03()
        {
            var result = ProductList.Where(p => p.UnitPrice < 25m).OrderBy(p => p.UnitPrice);
            foreach (var item in result)
            {
                WriteLine(item);
            }
        }
        public static void Qustion_04()
        {
            var result = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            WriteLine(result);
        }
        public static void Qustion_05()
        {
            int[] ids = { 3, 9, 13, 18 };
            var Num = ids.Contains(9);
            WriteLine(Num);
        }
        public static void Qustion_06()
        {
            var result = ProductList.GroupBy(p => p.Category).Select(s => new
            {
                s.Key,
                count = s.Count()
            });
            foreach (var categ in result)
            {
                WriteLine(categ);
            }
        }
        public static void Qustion_07()
        {
            var result = ProductList.GroupBy(p => p.Category).ToList();
            foreach (var item in result)
            {
                WriteLine($"* {item.Key}");
                WriteLine("=====================");
                foreach (var item2 in item)
                {
                    WriteLine($"{item2.ProductName}");
                }
                WriteLine("=====================");
            }
        }
        public static void Qustion_08()
        {
            var result = from p in ProductList
                         group p by p.Category
                       into g
                         where g.Count() > 3
                         select g;
            foreach (var item in result)
            {
                WriteLine(item.Key);
            }
        }
        public static void Qustion_09()
        {
            var result = from c in CustomerList
                         group c by c.Country
                         into g
                         select new
                         {
                             g.Key,
                             totalOrder = g.Count()
                         };
            foreach (var item in result)
            {
                WriteLine(item);
            }
        }
        public static void Qustion_10()
        {
            var result = ProductList.Where(p => p.UnitsInStock > 0).Sum(p => p.UnitsInStock);
            WriteLine($"TotalNumberOfUnitsInStock:{result}");
        }
        public static void Qustion_11()
        {
            var CHEAPEST = ProductList.MinBy(p => p.UnitPrice);
            var EXPENSIVE = ProductList.MaxBy(p => p.UnitPrice);
            WriteLine($"Lowest_product_price:  {CHEAPEST}$");
            WriteLine($"Most_Expensive_product:  {EXPENSIVE}$");
        }
        public static void Qustion_12()
        {
            var productNmaes = ProductList.Select(p => p.ProductName).ToHashSet();
            foreach (var product in productNmaes)
            {
                WriteLine(product);
            }
        }
        public static void Qustion_13()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 }; int[] setB = { 3, 6, 9, 12, 15, 13 };
            var Ids = setA.Except(setB);
            foreach (int i in Ids)
            {
                WriteLine(i);
            }
        }
        public static void Qustion_14()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" }; string[] list2 = { "france", "SPAIN", "Italy" };
            var cuntry = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            foreach (var c in cuntry)
            {
                WriteLine(c);
            }
        }
        public static void Qustion_15()
        {
            var productNmaes = ProductList.ToDictionary(p => p.ProductID);
            WriteLine(productNmaes[18]);
        }
        public static void Qustion_16()
        {
            var firstProduct = ProductList.First(p => p.UnitPrice > 50m);
            WriteLine(firstProduct);
        }
        public static void Qustion_17()
        {
            var firstProduct = ProductList.FirstOrDefault(p => p.UnitPrice > 500m);
            WriteLine(firstProduct);
        }
        public static void Qustion_18()
        {
            var tableSeven = Enumerable.Range(0, 13);
            foreach (var n in tableSeven)
            {
                Write($"{n} * 7 = {n * 7}||");
            }
        }
        public static void Qustion_19()
        {
            var evenNum = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
            foreach (var n in evenNum)
            {
                WriteLine(n);
            }
        }
        public static void Qustion_20()
        {
            var productName = ProductList.Select(p => p.ProductName).Take(3);
            var companyName = CustomerList.Select(c => c.CustomerName).Take(3);
            var all = productName.Concat(companyName);
            foreach (var item in all)
            {
                WriteLine(item);
            }
        }
        public static void Qustion_21()
        {
            var productName = ProductList.Select(p => p.ProductName).Take(3);
            var companyName = CustomerList.Select(c => c.CustomerName).Take(3);
            var all = productName.Zip(companyName, (p, c) => $"{p} sold to {c}");
            foreach (var item in all)
            {
                WriteLine(item);
            }
        }

    }
}
