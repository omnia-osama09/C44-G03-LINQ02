using System.Collections.Generic;
using static Assigment02.Data.ListGenerator;
namespace Assigment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 LINQ - Element Operators
            #region Q1
            //var Result = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(Result);
            #endregion
            #region Q2
            //var Result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(Result);
            #endregion
            #region Q3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0};
            //var Result = Arr.Where(n => n > 5).ElementAtOrDefault(1);
            //Console.WriteLine(Result); // 8
            ////foreach (var item in Result)
            ////{
            ////    Console.Write($"{ item} "); // 9 8 6 7
            ////}
            #endregion
            #endregion
            #region Part02 LINQ - Aggregate Operators
            #region Q1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.Where(n => n % 2 != 0).Count();
            //Console.WriteLine(Result);
            #endregion
            #region Q2
            //var Result = CustomerList?.Select(c => new
            //{
            //    c.CustomerName,
            //    numOfOrders = c.Orders?.Count(),
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q3
            //var Result = ProductList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    Count = c.Count()
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"{item.Category} - Products: {item.Count}");
            //}

            #endregion
            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.Sum();
            //Console.WriteLine(Result);
            #endregion
            #region Q5
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result = words.Sum(w => w.Length);
            //Console.WriteLine(Result);
            #endregion
            #region Q6
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result = words.Min(w => w.Length);
            //Console.WriteLine(Result);
            #endregion
            #region Q7
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result = words.Max(w => w.Length);
            //Console.WriteLine(Result);
            #endregion
            #region Q8
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result = words.Average(w => w.Length);
            //Console.WriteLine(Result);
            #endregion
            #region Q9
            //var Result = ProductList?.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    TotalUnit = g.Sum(p => p.UnitsInStock)
            //});
            //if (Result != null)
            //{

            //    foreach (var item in Result)
            //    {
            //        Console.WriteLine($"{item.Category} - Total Uinit: {item.TotalUnit}");
            //    }
            //}
            #endregion
            #region Q10
            //var Result = ProductList?.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    CheapestPrice = g.Min(p => p.UnitPrice)
            //});
            //if (Result != null)
            //{

            //    foreach (var item in Result)
            //    {
            //        Console.WriteLine($"{item.Category} - Cheapest Price: {item.CheapestPrice}");
            //    }
            //}
            #endregion
            #region Q11
            //var Result = from p in ProductList
            //             group p by p.Category into g
            //             let CheapestPrice = g.Min(p => p.UnitPrice)
            //             from p in g
            //             where p.UnitPrice == CheapestPrice
            //             select new
            //             {
            //                 Category = g.Key,
            //                 ProductName = p.ProductName,
            //                 Price = p.UnitPrice,
            //             };
            //if (Result != null)
            //{

            //    foreach (var item in Result)
            //    {
            //        Console.WriteLine($"{item.Category} - {item.ProductName} - {item.Price}");
            //    }
            //}
            #endregion
            #region Q12
            //var Result = ProductList?.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    MostExpensivePrice = g.Max(p => p.UnitPrice)
            //});
            //if (Result != null)
            //{

            //    foreach (var item in Result)
            //    {
            //        Console.WriteLine($"{item.Category} - Most Expensive Price: {item.MostExpensivePrice}");
            //    }
            //}
            #endregion
            #region Q13
            //var Result = from p in ProductList
            //             group p by p.Category into g
            //             let MostExpensivePrice = g.Max(p => p.UnitPrice)
            //             from p in g
            //             where p.UnitPrice == MostExpensivePrice
            //             select new
            //             {
            //                 Category = g.Key,
            //                 ProductName = p.ProductName,
            //                 Price = p.UnitPrice,
            //             };
            //if (Result != null)
            //{

            //    foreach (var item in Result)
            //    {
            //        Console.WriteLine($"{item.Category} - {item.ProductName} - {item.Price}");
            //    }
            //}
            #endregion
            #region Q14
            //var Result = ProductList?.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    AveragePrice = g.Average(p => p.UnitPrice)
            //});
            //if (Result != null)
            //{

            //    foreach (var item in Result)
            //    {
            //        Console.WriteLine($"{item.Category} - Average Price: {item.AveragePrice}");
            //    }
            //}
            #endregion
            #endregion
            #region Part03 LINQ - Set Operators
            #region Q1
            //var Result = ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in Result) Console.WriteLine(item);
            #endregion
            #region Q2
            //var Result = ProductList!.Select(p => p.ProductName?.FirstOrDefault()?? '_')
            //    .Union(CustomerList!.Select(c => c.CustomerName?.FirstOrDefault()?? '_')).Distinct();
            //foreach (var item in Result) Console.WriteLine(item);
            #endregion
            #region Q3
            //var Result = ProductList!.Select(p => p.ProductName?.FirstOrDefault() ?? '_')
            //    .Intersect(CustomerList!.Select(c => c.CustomerName?.FirstOrDefault() ?? '_')).Distinct();
            //foreach (var item in Result) Console.WriteLine(item);
            #endregion
            #region Q4
            //var Result = ProductList!.Select(p => p.ProductName?.FirstOrDefault() ?? '_')
            //    .Except(CustomerList!.Select(c => c.CustomerName?.FirstOrDefault() ?? '_')).Distinct();
            //foreach (var item in Result) Console.WriteLine(item);
            #endregion
            #region Q5
            //var Result = ProductList!.Select(p => p.ProductName != null && p.ProductName.Length >= 3 ?
            //p.ProductName[^3..]
            //: p.ProductName ?? string.Empty)
            //    .Concat(CustomerList!.Select(c => c.CustomerName != null && c.CustomerName.Length >= 3 ?
            //    c.CustomerName[^3..] : c.CustomerName ?? string.Empty));
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion
            #region Part04 LINQ - Partitioning Operators
            #region Q1
            //var Result = CustomerList!.Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders!).Take(3);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q2
            //var Result = CustomerList!.Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders!).Skip(2);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #region Q3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.TakeWhile((N, I) => N >= I);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.SkipWhile(N => N %3 != 0);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #region Q5
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.Select((N, I) => new
            //{
            //    Number = N,
            //    Index = I
            //}).SkipWhile(x => x.Number >= x.Index ).Select(x => x.Number);
            //foreach (var item in Result)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion
            #endregion
            #region Part05 LINQ - Quantifiers
            #region Q1
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result = words.Any(w => w.Contains("ei", StringComparison.OrdinalIgnoreCase));
            //Console.WriteLine(Result);
            #endregion
            #region Q2
            //var Result = ProductList!.GroupBy(p => p.Category)
            //    .Where(g => g.Any(p => p.UnitsInStock == 0));
            //foreach (var Category in Result)
            //{
            //    Console.WriteLine($"Category: {Category.Key}");
            //    foreach (var item in Category)
            //    {
            //        Console.WriteLine($"{item.ProductName}, Stock: {item?.UnitsInStock}");
            //    }
            //}
            #endregion
            #region Q3
            //var Result = ProductList!.GroupBy(p => p.Category)
            //    .Where(g => g.All(p => p.UnitsInStock > 0));
            //foreach (var Category in Result)
            //{
            //    Console.WriteLine($"Category: {Category.Key}");
            //    Console.WriteLine("============");
            //    foreach (var item in Category)
            //    {
            //        Console.WriteLine($"{item.ProductName}, Stock: {item?.UnitsInStock}");
            //    }
            //    Console.WriteLine("============");
            //}
            #endregion
            #endregion
            #region Part06 LINQ – Grouping Operators
            #region Q1
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var Result = numbers.GroupBy(n => n % 5);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Numbers with a remainder of {item.Key} when divided by 5:");
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //}
            #endregion
            #region Q2
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result = words.GroupBy(w => w.Trim()[0].ToString().ToUpper());
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"First letter: {item.Key}");
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1.Trim());
            //    }
            //}
            #endregion
            #region Q3
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };
            //var Result = Arr.Select(w => w.Trim())
            //    .GroupBy(w => String.Concat(w.OrderBy(c => c)), StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Result)
            //{
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine(".........");
            //}
            #endregion
            #endregion
        }
    }
}
