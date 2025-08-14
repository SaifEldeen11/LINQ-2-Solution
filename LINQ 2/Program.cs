// This Code was made by Eng Saif :)
using LINQ_2.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using static LINQ_2.Data.ListGenerator;
namespace LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Restriction
            //// 1.
            //var result = ProductList.Where(p => p.UnitsInStock == 0);
            //// 2.
            //result = ProductList.Where(p => p.UnitPrice > 3);
            //// 3.
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var valuesOnly = Arr
            //    .Select((S, I) => new { Name = S, Value = I })
            //    .Where(x => x.Name.Length < x.Value)
            //    .Select(x => x.Value);
            //foreach (var item in valuesOnly)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Element Operators
            //var result = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            // result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result2 = Arr.Where(n => n> Arr[0]).Skip(1).FirstOrDefault();
            //Console.WriteLine(result2) ; // 8
            #endregion

            #region Aggregate Operators
            #region 1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var odd = Arr.Count(n => n % 2 == 1); 
            #endregion

            #region 2
            //var result = CustomerList.
            //    Select(c => new
            //    {
            //        c.CustomerName,
            //        OrderCount = c.Orders.Count(),
            //    }

            //    );
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            //var Clist = ProductList.GroupBy(p => p.Category)
            //    .Select(g => new { Category = g.Key, ProductCount = g.Count() }); 
            #endregion

            #region All DicEnglish
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count();
            //Console.WriteLine(result);
            //string[] DicEnglish = File.ReadAllLines("dictionary_english.txt");
            //result = DicEnglish.Sum(s => s.Length);
            //Console.WriteLine(result);
            //result = DicEnglish.Min(s => s.Length);
            //Console.WriteLine(result);
            //result = DicEnglish.Max(s => s.Length);
            //Console.WriteLine(result);
            //double res;
            //res = DicEnglish.Average(s => s.Length);
            //Console.WriteLine(result); 
            #endregion


            #region from 9 - 14
            //  var result2 = from p in ProductList
            //             group p by p.Category into g
            //             select new
            //             {
            //                 Category = g.Key,
            //                 TotalUnits = g.Sum(p => p.UnitsInStock)
            //             };
            //foreach (var item in result2)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Total Units: {item.TotalUnits}");
            //}
            //var result3 = from p in ProductList
            //          group p by p.Category into g
            //          select new
            //          {
            //              Category = g.Key,
            //              TotalUnits = g.Min(p => p.UnitPrice)

            //          };

            //  var result4 = from p in ProductList
            //          group p by p.Category into g
            //          let minPrice = g.Min(p => p.UnitPrice)   // find the cheapest price in the category
            //          select new
            //          {
            //              Category = g.Key,
            //              Products = g.Where(p => p.UnitPrice == minPrice)
            //          };
            //var result5 = from p in ProductList
            //              group p by p.Category into g
            //              select new
            //              {
            //                  Category = g.Key,
            //                  Products = g.Max(p => p.UnitPrice)
            //              };
            //var result6 = from p in ProductList
            //              group p by p.Category into g
            //              let maxPrice= g.Max(p => p.UnitPrice)
            //              select new
            //              {
            //                  Category = g.Key,
            //                  Products = g.Where(p => p.UnitPrice == maxPrice)
            //              };

            //var result7 = from p in ProductList
            //              group p by p.Category into g
            //              select new
            //              {
            //                  Category = g.Key,
            //                  Products = g.Average(p => p.UnitPrice)
            //              }; 
            #endregion


            #endregion

            #region Set Operators

            #region 1
            //var result = ProductList.Select(p => p.Category).Distinct().ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 2
            //var uniqueFirstLetter = (from p in ProductList
            //                         let firstLetter = p.ProductName[0]
            //                         select firstLetter).Union(
            //                         from c in CustomerList
            //                         let firstLetter = c.CustomerName[0]
            //                         select firstLetter
            //    )
            //                         .Distinct().OrderBy(c => c).ToList();

            //foreach (var item in uniqueFirstLetter)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 3
            //var CommonFirstLetter = (from p in ProductList
            //                         let firstletter = p.ProductName[0]
            //                         select firstletter).Intersect(
            //                        from c in CustomerList
            //                        let firstletter = c.CustomerName[0]
            //                        select firstletter
            //                        ).OrderBy(c => c).ToList();


            //foreach (var item in CommonFirstLetter)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 4
            //var NotCommonFirstLetter = (from p in ProductList
            //                         let firstletter = p.ProductName[0]
            //                         select firstletter).Except(
            //                        from c in CustomerList
            //                        let firstletter = c.CustomerName[0]
            //                        select firstletter
            //                        ).OrderBy(c => c).ToList();


            //foreach (var item in NotCommonFirstLetter)
            //{
            //    Console.WriteLine(item);
            //}  
            #endregion

            #region 5
            //        var CommonFirstThreeLetters =
            //        (from p in ProductList
            //        let firstThreeLetters = p.ProductName.Substring(0, 3)
            //        select firstThreeLetters
            //        )
            //         .Concat
            //(
            //    from c in CustomerList
            //    let firstThreeLetters = c.CustomerName.Substring(0, 3)
            //    select firstThreeLetters
            //)
            //.OrderBy(c => c)
            //.ToList();

            //        foreach (var item in CommonFirstThreeLetters)
            //        {
            //            Console.WriteLine(item);
            //        } 
            #endregion
            #endregion

            #region Partitioning Operators

            #region 1
            //var result = (
            //    from c in CustomerList
            //    where c.City == "Washington"
            //    from o in c.Orders
            //    select o).Take(3).ToList();

            //foreach (var order in result)
            //{
            //    Console.WriteLine($"{order.OrderID} - {order.OrderDate}");
            //} 
            #endregion

            #region 2
            //var result = (
            //    from c in CustomerList
            //    where c.City == "Washington"
            //    from o in c.Orders
            //    select o).Skip(2).ToList();

            //foreach (var order in result)
            //{
            //    Console.WriteLine($"{order.OrderID} - {order.OrderDate}");
            //} 
            #endregion

            #region 3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((n, i) => n > i);
            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //} 
            #endregion

            #region 4
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile((n)=> n%3!=0);
            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //} 
            #endregion

            #region 5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile((n, i) => n >= i);
            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //}
            #endregion
            #endregion

            #region Quantifiers
            #region 1
            //string[] DicEnglish = File.ReadAllLines("dictionary_english.txt");
            //var result = DicEnglish.Any(w => w.Contains("ei"));
            //Console.WriteLine(result); 
            #endregion

            #region 2
            //var result = from p in ProductList
            //             group p by p.Category into g
            //             where g.Any(p => p.UnitsInStock == 0)
            //             select g;

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Key}");
            //    foreach (var product in group)
            //    {
            //        Console.WriteLine($" - {product.ProductName} (Units in Stock: {product.UnitsInStock})");
            //    }
            //} 
            #endregion

            #region 3
            //var result = from p in ProductList
            //             group p by p.Category into g
            //             where g.All(p => p.UnitsInStock > 0)
            //             select g;

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Key}");
            //    foreach (var product in group)
            //    {
            //        Console.WriteLine($" - {product.ProductName} (Units in Stock: {product.UnitsInStock})");
            //    }
            //} 
            #endregion
            #endregion

            #region Grouping Operators

            #region 1
            //List<int> numbers = new List<int>{ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var result = from n in numbers
            //             group n by n % 5 into g
            //             orderby g.Key
            //             select g;

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Remainder : {group.Key}");
            //    foreach (var number in group)
            //    {
            //        Console.WriteLine($" - {number}");
            //    }
            //} 
            #endregion

            #region 2
            //string[] DicEnglish = File.ReadAllLines("dictionary_english.txt");
            //var result = from w in DicEnglish
            //             let firstLetter = w[0]
            //             group w by firstLetter into g
            //             select g;
            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Words starting with '{group.Key}':");
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine($"  {word}");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region 3
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };
            //var result = Arr.GroupBy(word => String.Concat(word.OrderBy(c => c)));
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Group: {string.Join(", ", item)}");
            //}
            #endregion

            #endregion

            #region Transformation

            #region 1
            //var result = ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 2
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(w => new
            //{
            //    Lower = w.ToLower(),
            //    Upper = w.ToUpper(),
            //});
            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //} 
            #endregion

            #region 3
            //var result = ProductList.Select(p => new
            //{
            //    Price = p.UnitPrice,
            //    Name = p.ProductName,
            //    UnitInStock = p.UnitsInStock,
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var valueIndexPairs = Arr.Select((value, index) => new { value, index });

            //var query = from pair in valueIndexPairs
            //            select new
            //            {
            //                Value = pair.value,
            //                Index = pair.index,
            //                MatchesIndex = pair.value == pair.index
            //            };

            //foreach (var pair in query)
            //{
            //    Console.WriteLine($"MatchesIndex: {pair.MatchesIndex}");
            //} 
            #endregion
            #endregion

        }
    }
}
