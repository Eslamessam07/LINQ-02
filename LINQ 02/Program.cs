using LINQ_02.Models;
using System.Linq;
using static LINQ_02.DataSources.Source;

namespace LINQ_02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            //var topProducts = ProductList
            //    .OrderByDescending(p => p.UnitPrice)
            //    .Take(3);
            #endregion

            #region Q2
            //int page = 2;
            //int size = 5;

            //var pageResult = ProductList
            //    .Skip((page - 1) * size)
            //    .Take(size);
            #endregion

            #region Q3
            //var takeWhileResult = ProductList
            //    .OrderBy(p => p.UnitPrice)
            //    .TakeWhile(p => p.UnitPrice < 25);
            #endregion

            #region Q4
            //bool allInStock = ProductList
            //    .Where(p => p.Category == "Seafood")
            //    .All(p => p.UnitsInStock > 0);

            //Console.WriteLine(allInStock);
            #endregion

            #region Q5
            //int[] numbers = { 3, 9, 13, 18 };

            //Console.WriteLine(numbers.Contains(9));
            #endregion

            #region Q6
            //var groups = ProductList.GroupBy(p => p.Category);

            //foreach (var g in groups)
            //{
            //    Console.WriteLine($"== {g.Key} == ({g.Count()})");

            //    foreach (var item in g)
            //    {
            //        Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //    }
            //}
            #endregion

            #region Q7
            //var groupedNames = ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Cat = g.Key,
            //        Products = g.Select(x => x.ProductName)
            //    });

            //foreach (var g in groupedNames)
            //{
            //    Console.WriteLine($"Count = {g.Products.Count()}");

            //    foreach (var name in g.Products)
            //    {
            //        Console.WriteLine(name);
            //    }
            //}
            #endregion

            #region Q8
            //var filteredGroups = ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.Count() > 3);

            //foreach (var g in filteredGroups)
            //{
            //    Console.WriteLine($"Category: {g.Key} - Total: {g.Count()}");

            //    foreach (var p in g)
            //    {
            //        Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //    }
            //}
            #endregion

            #region Q9 (Query Syntax)
            //var countryData =
            //    from c in CustomerList
            //    group c by c.Country into grp
            //    select new
            //    {
            //        CountryName = grp.Key,
            //        CustomersNumber = grp.Count(),
            //        TotalOrders = grp.SelectMany(x => x.Orders).Sum(o => o.Total)
            //    };
            #endregion

            #region Q10
            //var stockSum = ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine("Total Stock = " + stockSum);
            #endregion

            #region Q11
            //var minProduct = ProductList.MinBy(p => p.UnitPrice);
            //var maxProduct = ProductList.MaxBy(p => p.UnitPrice);

            //Console.WriteLine($"Min: {minProduct.ProductName} - {minProduct.UnitPrice}");
            //Console.WriteLine($"Max: {maxProduct.ProductName} - {maxProduct.UnitPrice}");
            #endregion

            #region Q12
            //var categories = ProductList
            //    .Select(p => p.Category)
            //    .Distinct();
            //#endregion

            //#region Q13
            //int[] a = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] b = { 3, 6, 9, 12, 15, 13 };

            //var diff = a.Except(b);
            #endregion

            #region Q14
            //string[] l1 = { "Germany", "France", "UK", "Spain" };
            //string[] l2 = { "france", "SPAIN", "Italy" };

            //var countries = l1.Except(l2, StringComparer.OrdinalIgnoreCase);
            #endregion

            #region Q15
            //var dictionary = ProductList.ToDictionary(p => p.ProductID);

            //if (dictionary.TryGetValue(18, out var prod))
            //{
            //    Console.WriteLine(prod.ProductName + " - " + prod.UnitPrice);
            //}
            #endregion

            #region Q16
            //var firstExpensive = ProductList.FirstOrDefault(p => p.UnitPrice > 50);

            //Console.WriteLine(firstExpensive != null
            //    ? firstExpensive.ProductName + " - " + firstExpensive.UnitPrice
            //    : "Not Found");
            //#endregion

            //#region Q17
            //var over500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            //Console.WriteLine(over500 != null
            //                ? $"{over500.ProductName} - {over500.UnitPrice}"
            //                : "No product found");
            #endregion

            #region Q18
            //int num = 7;

            //var table = Enumerable.Range(1, 12)
            //    .Select(i => new
            //    {
            //        Text = num + " x " + i,
            //        Result = num * i
            //    });

            //foreach (var t in table)
            //{
            //    Console.WriteLine($"{t.Text} = {t.Result}");
            //}
            #endregion

            #region Q19
            //var evens = Enumerable.Range(1, 30)
            //    .Where(x => x % 2 == 0);

            //foreach (var e in evens)
            //{
            //    Console.WriteLine(e);
            //}
            #endregion

            #region Q20
            //var prods = ProductList.Take(3).Select(p => p.ProductName);
            //var custs = CustomerList.Take(3).Select(c => c.CompanyName);

            //var merged = prods.Concat(custs);
            #endregion

            #region Q21
            //var zipped =
            //    ProductList.Take(3)
            //    .Select(p => p.ProductName)
            //    .Zip(CustomerList.Take(3).Select(c => c.CompanyName),
            //    (p, c) => $"{p} sold to {c}");
            #endregion

        }
    }
}