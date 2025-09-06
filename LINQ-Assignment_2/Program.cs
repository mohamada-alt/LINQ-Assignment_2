using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Threading;
using Demo01;
using Demo01.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Demo01.ListGenerator;
namespace LinqDemo
{
    internal class Program
    {
        
        static void Main(string[] args)
        {


            List<Customer> customers = ListGenerator.Customers;  
            List<Product> products = ListGenerator.Products;       

           
            string[] words = File.ReadAllLines("dictionary_english.txt");

            Console.WriteLine("===== LINQ Queries =====\n");

            #region LINQ - Aggregate Operators
            //Q1: 
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int oddCount = Arr.Count(n => n % 2 == 1);
            Console.WriteLine($"Number of odd numbers = {oddCount}");

            //Q2: 
            var q2 = from c in customers
                     select new { c.CustomerID, OrdersCount = c.Orders.Count() };
            Console.WriteLine("Q2:");
            foreach (var item in q2) Console.WriteLine($"{item.CustomerID}: {item.OrdersCount}");
            Console.WriteLine();

            //Q3: 
            var q3 = from p in products
                     group p by p.Category into g
                     select new { Category = g.Key, Count = g.Count() };
            Console.WriteLine("Q3:");
            foreach (var item in q3) Console.WriteLine($"{item.Category}: {item.Count}");
            Console.WriteLine();

            //Q4:

            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int total = Arr1.Sum();
            Console.WriteLine($"Total = {total}");

            //Q5:

            var q5 = words.Sum(w => w.Length);
            Console.WriteLine($"Q5: Total characters = {q5}\n");

            //Q6:

            var q6 = words.Min(w => w.Length);
            Console.WriteLine($"Q6: Shortest word length = {q6}\n");

            //Q7:

            var q7 = words.Max(w => w.Length);
            Console.WriteLine($"Q7: Longest word length = {q7}\n");

            //Q8:

            var q8 = words.Average(w => w.Length);
            Console.WriteLine($"Q8: Average word length = {q8}\n");

            //Q9:

            var q9 = from p in products
                     group p by p.Category into g
                     select new { Category = g.Key, TotalStock = g.Sum(p => p.UnitsInStock) };
            Console.WriteLine("Q9:");
            foreach (var item in q9) Console.WriteLine($"{item.Category}: {item.TotalStock}");
            Console.WriteLine();

            //Q10:

            var q10 = from p in products
                      group p by p.Category into g
                      select new { Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) };
            Console.WriteLine("Q10:");
            foreach (var item in q10) Console.WriteLine($"{item.Category}: {item.CheapestPrice}");
            Console.WriteLine();

            //Q11:

            var q11 = from p in products
                      group p by p.Category into g
                      let minPrice = g.Min(p => p.UnitPrice)
                      select new { Category = g.Key, CheapestProducts = g.Where(p => p.UnitPrice == minPrice) };
            Console.WriteLine("Q11:");
            foreach (var item in q11)
            {
                Console.WriteLine($"{item.Category}:");
                foreach (var p in item.CheapestProducts) Console.WriteLine($" - {p.ProductName} ({p.UnitPrice})");
            }
            Console.WriteLine();

            //Q12:

            var q12 = from p in products
                      group p by p.Category into g
                      select new { Category = g.Key, ExpensivePrice = g.Max(p => p.UnitPrice) };
            Console.WriteLine("Q12:");
            foreach (var item in q12) Console.WriteLine($"{item.Category}: {item.ExpensivePrice}");
            Console.WriteLine();

            //Q13:

            var q13 = from p in products
                      group p by p.Category into g
                      let maxPrice = g.Max(p => p.UnitPrice)
                      select new { Category = g.Key, ExpensiveProducts = g.Where(p => p.UnitPrice == maxPrice) };
            Console.WriteLine("Q13:");
            foreach (var item in q13)
            {
                Console.WriteLine($"{item.Category}:");
                foreach (var p in item.ExpensiveProducts) Console.WriteLine($" - {p.ProductName} ({p.UnitPrice})");
            }
            Console.WriteLine();

            //Q14:

            var q14 = from p in products
                      group p by p.Category into g
                      select new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) };
            Console.WriteLine("Q14:");
            foreach (var item in q14) Console.WriteLine($"{item.Category}: {item.AvgPrice}");
            Console.WriteLine();
            #endregion

            #region LINQ - Set Operators
            //Q1:

            var q15 = products.Select(p => p.Category).Distinct();
            Console.WriteLine("Q15:");
            foreach (var cat in q15) Console.WriteLine(cat);
            Console.WriteLine();

            //Q2:

            var q16 = products.Select(p => p.ProductName[0])
                              .Union(customers.Select(c => c.CustomerName[0]))
                              .Distinct();
            Console.WriteLine("Q16:");
            foreach (var c in q16) Console.WriteLine(c);
            Console.WriteLine();

            //Q3:

            var q17 = products.Select(p => p.ProductName[0])
                              .Intersect(customers.Select(c => c.CustomerName[0]));
            Console.WriteLine("Q17:");
            foreach (var c in q17) Console.WriteLine(c);
            Console.WriteLine();

            //Q4:

            var q18 = products.Select(p => p.ProductName[0])
                              .Except(customers.Select(c => c.CustomerName[0]));
            Console.WriteLine("Q18:");
            foreach (var c in q18) Console.WriteLine(c);
            Console.WriteLine();
            #endregion

            #region LINQ - Element Operators
            //Q1:

            var q19 = products.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"Q19: {q19?.ProductName ?? "None"}\n");

            //Q2:

            var q20 = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine($"Q20: {q20?.ProductName ?? "None"}\n");

            #endregion

            #region LINQ - Partitioning Operators
            //Q1:

            var q21 = (from c in customers
                       where c.City == "Washington"
                       from o in c.Orders
                       select o).Take(3);
            Console.WriteLine("Q21:");
            foreach (var o in q21) Console.WriteLine(o);
            Console.WriteLine();

            //Q2:

            var q22 = (from c in customers
                       where c.City == "Washington"
                       from o in c.Orders
                       select o).Skip(2);
            Console.WriteLine("Q22:");
            foreach (var o in q22) Console.WriteLine(o);
            Console.WriteLine();

            //Q3:

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result3 = numbers
                          .TakeWhile((num, index) => num >= index);

            Console.WriteLine("Q3 Result:");
            foreach (var n in result3)
                Console.WriteLine(n);

            //Q4:

            int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result4 = numbers1
                          .SkipWhile(num => num % 3 != 0);

            Console.WriteLine("Q4 Result:");
            foreach (var n in result4)
                Console.WriteLine(n);
            #endregion

            #region LINQ - Quantifiers
            //Q1:

            var q23 = words.Any(w => w.Contains("ei"));
            Console.WriteLine($"Q23: {q23}\n");

            //Q2:

            var q24 = from p in products
                      group p by p.Category into g
                      where g.Any(p => p.UnitsInStock == 0)
                      select g;
            Console.WriteLine("Q24:");
            foreach (var group in q24)
            {
                Console.WriteLine(group.Key);
                foreach (var p in group) Console.WriteLine($" - {p.ProductName}");
            }
            Console.WriteLine();

            //Q3:

            var q25 = from p in products
                      group p by p.Category into g
                      where g.All(p => p.UnitsInStock > 0)
                      select g;
            Console.WriteLine("Q25:");
            foreach (var group in q25)
            {
                Console.WriteLine(group.Key);
                foreach (var p in group) Console.WriteLine($" - {p.ProductName}");
            }
            #endregion

            #region LINQ – Grouping Operators
            //Q1:


            List<int> numbers2 = new List<int>
        {
            0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15
        };

            var groups = from n in numbers2
                         group n by n % 5 into g
                         select g;

            foreach (var group in groups)
            {
                Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");

                foreach (var num in group)
                {
                    Console.WriteLine(num);
                }

                Console.WriteLine();
            }

            //Q2:

            string[] words1 = File.ReadAllLines("dictionary_english.txt");

            var groups1 = from w in words1
                          where !string.IsNullOrWhiteSpace(w)
                          group w by char.ToUpper(w[0]) into g
                          orderby g.Key
                          select g;

            foreach (var group in groups1)
            {
                Console.WriteLine($"Words starting with '{group.Key}':");

                foreach (var word in group.Take(10))
                {
                    Console.WriteLine(word);
                }

                Console.WriteLine("...");
            }

            //Q3:

            string[] Arr5 = { "from", "salt", "earn", "last", "near", "form" };

            var groups5 = Arr5.GroupBy(
                word => new string(word.OrderBy(c => c).ToArray()),
                (key, group) => new { Key = key, Words = group.ToList() }
            );

            foreach (var g in groups5)
            {
                Console.WriteLine($"Group Key (sorted chars): {g.Key}");
                foreach (var word in g.Words)
                {
                    Console.WriteLine($"  {word}");
                }
                Console.WriteLine();
            }

            #endregion



        }
    }
}
