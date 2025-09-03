using Demo01;
using System.Collections.Generic;
using static Demo01.ListGenerator;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = File.ReadAllLines("dictionary_english.txt");

            #region Aggregate Operators

            #region 1.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Count(num => num % 2 != 0);

            //Console.WriteLine(result);
            #endregion

            #region 2.
            //var result = CustomerList.Select(customer => new
            //{
            //    customer.CustomerID,
            //    customer.CustomerName,
            //    ordersCount = customer.Orders.Count()
            //});

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 3.
            //var result = ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    ProductsCount = g.Count()
            //});

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 4.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Sum(x => x);

            //Console.WriteLine(result);
            #endregion

            #region 5.
            //var result = words.Sum(words => words.Length);
            //Console.WriteLine(result);
            #endregion

            #region 6.
            //var result = words.Min(word => word.Length);
            //Console.WriteLine(result);
            #endregion

            #region 7.
            //var result = words.Max(word => word.Length);
            //Console.WriteLine(result);
            #endregion

            #region 8.
            //var result = words.Average(word => word.Length);
            //Console.WriteLine(result);
            #endregion

            #region 9.
            //var result = ProductList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    TotalUnitsInStock = c.Sum(p => p.UnitsInStock)
            //});

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 10.
            //var result = ProductList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    CheapestProduct = c.Min(p => p.UnitPrice),
            //});

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 11.
            //var result = from product in ProductList
            //             group product by product.Category
            //             into category
            //             let minPrice = category.Min(p => p.UnitPrice)
            //             from product in category
            //             select new
            //             {
            //                 Category = category.Key,
            //                 ProductName = product.ProductName,
            //                 CheapestProduct = minPrice,
            //             };


            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 12.
            //var result = ProductList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    MostExpensiveProduct = c.Max(p => p.UnitPrice),
            //});

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 13.
            //var result = from product in ProductList
            //             group product by product.Category
            //             into category
            //             let maxPrice = category.Max(p => p.UnitPrice)
            //             from product in category
            //             select new
            //             {
            //                 Category = category.Key,
            //                 ProductName = product.ProductName,
            //                 MostExpensiveProduct = maxPrice,
            //             };


            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 14.
            //var result = ProductList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    AveragePrice = c.Average(p => p.UnitPrice),
            //});

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #endregion

            #region Set Operators
            #region 1.
            //var categories1 = ProductList.Select(p => p.Category);
            //var categories2 = ProductList.Select(p => p.Category);

            //var result = categories1.Union(categories2);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 2.
            //var seq1 = ProductList.Select(x => x.ProductName[0]);
            //var seq2 = CustomerList.Select(x => x.CustomerName[0]);

            //var result = seq1.Union(seq2);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 3.
            //var seq1 = ProductList.Select(x => x.ProductName[0]);
            //var seq2 = CustomerList.Select(x => x.CustomerName[0]);

            //var result = seq1.Intersect(seq2);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 4.
            //var seq1 = ProductList.Select(x => x.ProductName[0]);
            //var seq2 = CustomerList.Select(x => x.CustomerName[0]);

            //var result = seq1.Except(seq2);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #endregion

            #region Element Operators
            #region 1.
            //var result = ProductList.First(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);
            #endregion

            #region 2.
            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);
            #endregion
            #endregion

            #region Partitioning Operators

            #region 1.
            //var result = CustomerList
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders, (c, o) => new
            //    {
            //        c.CustomerName,
            //        o.OrderID,
            //        o.OrderDate,
            //        o.Total
            //    })
            //    .Take(3);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 2.
            //var result = CustomerList
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders, (c, o) => new
            //    {
            //        c.CustomerName,
            //        o.OrderID,
            //        o.OrderDate,
            //        o.Total
            //    })
            //    .Skip(2);

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region 3.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((numbers, index) => numbers > index);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 4.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile(num => num % 3 != 0);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #endregion

            #region Quantifiers

            #region 1.
            //var result = words.Any(w => w.Contains("ei"));
            //Console.WriteLine(result);
            #endregion

            #region 2.
            //var result = from p in ProductList
            //             group p by p.Category into c
            //             where c.Any(prod => prod.UnitsInStock == 0)
            //             select new
            //             {
            //                 Category = c.Key,
            //                 Products = c.ToList()
            //             };


            //foreach (var C in result)
            //{
            //    Console.WriteLine($"Category: {C.Category}");
            //    foreach (var prod in C.Products)
            //    {
            //        Console.WriteLine(prod.ProductName);
            //    }
            //    Console.WriteLine("===========================");
            //}
            #endregion

            #region 3.
            //var result = from p in ProductList
            //             group p by p.Category into c
            //             where c.All(prod => prod.UnitsInStock > 0)
            //             select new
            //             {
            //                 Category = c.Key,
            //                 Products = c.ToList()
            //             };


            //foreach (var C in result)
            //{
            //    Console.WriteLine($"Category: {C.Category}");
            //    foreach (var prod in C.Products)
            //    {
            //        Console.WriteLine(prod.ProductName);
            //    }
            //    Console.WriteLine("===========================");
            //}
            #endregion
            #endregion

            #region Grouping Operators

            #region 1.
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result = numbers.GroupBy(num => num % 5);

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Numbers With Remainder Of {item.Key} When Divided By 5: ");
            //    foreach (var item1 in item)
            //        Console.WriteLine(item1);
            //}

            #endregion

            #region 2.
            //var result = words.GroupBy(w => w[0]);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Words Starts With Letter {group.Key}:");
            //    foreach (var word in group)
            //        Console.WriteLine(word);
            //}

            #endregion

            #region 3.
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var result = Arr.Select(w => w.Trim()).GroupBy(w => String.Concat(w.OrderBy(c => c)));

            //foreach (var item in result)
            //{
            //    foreach (var item1 in item)
            //        Console.WriteLine(item1);

            //    Console.WriteLine("....");
            //}

            #endregion
            #endregion
        }
    }
}
