using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using LINQ_2.Data;
using static System.Net.Mime.MediaTypeNames;

namespace LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // LINQ 2 ASSIGNMENT

            var ProductList = ListGenerator.ProductList;
            var CustomerList = ListGenerator.CustomerList;


            #region LINQ - Element Operators

            #region Q1 ==> Get first Product out of Stock 
            /*
            var Products = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(Products);
            */
            #endregion

            #region Q2 ==> Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            /*
            var products = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(products);
            */
            #endregion

            #region Q3 ==> Retrieve the second number greater than 5.
            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Number = Arr.Where(n => n > 5).ElementAt(1);
            Console.WriteLine(Number);
            */
            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Q1 ==> Uses Count to get the number of odd numbers in the array
            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Odd_Num = Arr.Count(n => n % 2 != 0);
            Console.WriteLine(Odd_Num);
            */
            #endregion

            #region Q2 ==> Return a list of customers and how many orders each has.
            /*
            var Customer_List = CustomerList.Select(c => new
            {
                Customer = c.CustomerName,
                NumberOfOrders = c.Orders.Count()
            });

            Printer<dynamic>.Print(Customer_List);
            */
            #endregion

            #region Q3 ==> Return a list of categories and how many products each has
            // ==> Used Nasted Call
            /*
            var result = ProductList.Select(p => new
            {
                Category = p.Category,
                NumberOfProduct = ProductList.Count(pr => pr.Category == p.Category)
            }).Distinct().ToList();

            Printer<dynamic>.Print(result);
            */
            #endregion

            #region Q4 ==> Get the total of the numbers in an array.
            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Total_num = Arr.Sum();
            Console.WriteLine(Total_num);
            */
            #endregion

            #region Q5 ==> Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            // ==> Reed The Path File Of dictionary_english.txt Into Array
            /*
            var Words = File.ReadAllLines(path: "dictionary_english.txt");

            var Count = Words.Sum(w => w.Length);
            Console.WriteLine(Count);
            */
            #endregion

            #region Q6 ==> Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            // ==> Reed The Path File Of dictionary_english.txt 
            /*
            var Words = File.ReadAllLines(path: "dictionary_english.txt");

            int Length = Words.Min(w => w.Length);
            Console.WriteLine(Length);
            */
            #endregion

            #region Q7 ==> Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            // ==> Reed The Path File Of dictionary_english.txt 
            /*
            var Words = File.ReadAllLines(path: "dictionary_english.txt");

            int Length = Words.Max(w => w.Length);
            Console.WriteLine(Length);
            */
            #endregion

            #region Q8 ==> Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            // ==> Reed The Path File Of dictionary_english.txt 
            /*
            var Words = File.ReadAllLines(path: "dictionary_english.txt");

            double Length = Words.Average(w => w.Length);
            Console.WriteLine(Length);
            */
            #endregion

            #region Q9 ==> Get the total units in stock for each product category.
            /*
            var Toltal_Units = ProductList.GroupBy(p => p.Category)
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        TotalUnites = pc.Sum(p => p.UnitsInStock)
                                    });

            Printer<dynamic>.Print(Toltal_Units);
            */
            #endregion

            #region Q10 ==> Get the cheapest price among each category's products
            /*
            var Cheapest_Price = ProductList.GroupBy(p => p.Category)
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        CheapestProduct = pc.Min(pr => pr.UnitPrice)
                                    });

            Printer<dynamic>.Print(Cheapest_Price);
            */
            #endregion

            #region Q11 ==> Get the products with the cheapest price in each category (Use Let)
            // ==> Here we Used Let
            /*
            var Results = from p in ProductList
                         group p by p.Category
                         into pc
                         let cheapest = pc.Where(p => p.UnitPrice == pc.Min(p => p.UnitPrice))
                         select cheapest;

            Printer<dynamic>.Print(Results);

            foreach (var item in Results)
            {

                foreach (var product in item)
                {
                    Console.WriteLine($"Category : {product.Category} , Name : {product.ProductName}, Price : {product.UnitPrice}");
                }
            }
            */
            #endregion

            #region Q12 ==> Get the most expensive price among each category's products.
            /*
            var Result = ProductList.GroupBy(p => p.Category)
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        MostExpensivePrice = pc.Max(pr => pr.UnitPrice)
                                    });

            Printer<dynamic>.Print(Result);
            */
            #endregion

            #region Q13 ==> Get the products with the most expensive price in each category.
            /*
            var Results = ProductList.GroupBy(p => p.Category)
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        ProductsWithMostExpensivePrice = pc.Where(p => p.UnitPrice == pc.Max(pr => pr.UnitPrice))
                                    });

            foreach (var item in Results)
            {
                Console.WriteLine("<=========>");
                Console.WriteLine($"CATAGORY ==> : {item.Category}");
                foreach (var product in item.ProductsWithMostExpensivePrice)
                {
                    Console.WriteLine(product);
                }
            }
            */
            #endregion

            #region Q14 ==> Get the average price of each category's products.
            /*
            var Results = ProductList.GroupBy(p => p.Category)
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        AVGPrice = pc.Average(pr => pr.UnitPrice)
                                    });

            Printer<dynamic>.Print(Results);
            */
            #endregion


















            #endregion

            #region LINQ - Set Operators

            #region Q1 ==> Find the unique Category names from Product List
            /*
            var catgories = ProductList.Select(p => p.Category).Distinct().ToList();
            Printer<string>.Print(catgories);
            */
            #endregion

            #region Q2 ==> Produce a Sequence containing the unique first letter from both product and customer names.
            /*
            var Results = ProductList.Select(p => p.ProductName[0]).Union(CustomerList.Select(c => c.CustomerName[0]));
            Printer<char>.Print(Results);
            */
            #endregion

            #region Q3 ==> Create one sequence that contains the common first letter from both product and customer names.
            /*
            var Results = ProductList.Select(p => p.ProductName[0]).Intersect(CustomerList.Select(c => c.CustomerName[0]));
            Printer<char>.Print(Results);
            */
            #endregion

            #region Q4 ==> Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            /*
            var Results = ProductList.Select(p => p.ProductName[0]).Except(CustomerList.Select(c => c.CustomerName[0]));
            Printer<char>.Print(Results);
            */
            #endregion

            #region Q5 ==> Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            /*
            var Results = CustomerList.Select(c => c.CustomerName[^3..])
                                    .Concat(ProductList.Select(p => p.ProductName[^3..]));

            Printer<string>.Print(Results);
            */
            #endregion





















            #endregion

            #region LINQ - Partitioning Operators

            #region Q1 ==> Get the first 3 orders from customers in Washington
            /*
            var ORDERD = CustomerList.Where(c => c.Region == "WA")
                                     .SelectMany(c => c.Orders)
                                     .Take(3)
                                     .ToList();

            Printer<Order>.Print(ORDERD);
            */
            #endregion

            #region Q2 ==> Get all but the first 2 orders from customers in Washington.
            /*
            var ORDERD = CustomerList.Where(c => c.Region == "WA")
                                     .SelectMany(c => c.Orders)
                                     .Skip(2)
                                     .ToList();

            Printer<Order>.Print(ORDERD);
            */
            #endregion

            #region Q3 ==> Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            /*
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = numbers.TakeWhile((num, index) => num > index);

            Printer<int>.Print(result);
            */
            #endregion

            #region Q4 ==> Get the elements of the array starting from the first element divisible by 3.
            /*
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = numbers.SkipWhile(n => n % 3 != 0).ToList();

            Printer<int>.Print(result);
            */
            #endregion

            #region Q5 ==> Get the elements of the array starting from the first element less than its position.
            /*
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = numbers.SkipWhile((n, i) => n >= i);
            Printer<int>.Print(result);
            */
            #endregion

            #endregion

            #region LINQ - Quantifiers

            #region Q1 ==> Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            // Reed From The Path dictionary_english.txt To uSed Data That Insert Into Dictionary
            /*
            var words = File.ReadAllLines("dictionary_english.txt");

            bool result = words.Any(w => w.Contains("ei"));
            Console.WriteLine(result);
            */
            #endregion

            #region Q2 ==> Return a grouped list of products only for categories that have at least one product that is out of stock.
            // Groubed By Catagories
            /*
            var result = ProductList.GroupBy(p => p.Category)
                                    .Where(p => p.Any(pr => pr.UnitsInStock == 0))
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        Products = pc.ToList()
                                    });


            Printer<dynamic>.Print(result);

            foreach (var item in result)
            {
                Console.WriteLine("<=================>");
                Console.WriteLine(item.Category);
                foreach (var product in item.Products)
                {
                    Console.WriteLine(product);
                }
            }
            */
            #endregion

            #region Q3 ==> Return a grouped list of products only for categories that have all of their products in stock.
            /*
            var result = ProductList.GroupBy(p => p.Category)
                                    .Where(p => p.All(pr => pr.UnitsInStock > 0))
                                    .Select(pc => new
                                    {
                                        Category = pc.Key,
                                        Products = pc.ToList()
                                    });



            foreach (var item in result)
            {
                Console.WriteLine("---------------");
                Console.WriteLine(item.Category);
                foreach (var product in item.Products)
                {
                    Console.WriteLine(product);
                }
            }
            */
            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region Q1 ==> Use group by to partition a list of numbers by their remainder when divided by 5
            /*
            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            var result = numbers.GroupBy(num => num % 5);

            foreach (var item in result)
            {
                Console.WriteLine("<=======>");
                Console.WriteLine($"REMINED : {item.Key}");
                foreach (var number in item)
                {
                    Console.WriteLine(number);
                }
            }
            */
            #endregion

            #region Q2 ==> Uses group by to partition a list of words by their first letter. Use dictionary_english.txt for Input
            /*
            var words = File.ReadAllLines("dictionary_english.txt");

            var result = words.GroupBy(w => w[0]);

            foreach (var item in result)
            {
                Console.WriteLine("<======>");
                Console.WriteLine($"First Letter : {item.Key}");
                foreach (var word in item)
                {
                    Console.WriteLine(word);
                }
            }
            */
            #endregion

            #region Q3 ==> Consider this Array as an Input ==> Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            /*
            String[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            var result  = Arr.GroupBy(w => w, new EqualityComparer());

            foreach (var item in result)
            {
                Console.WriteLine("<======>");
                Console.WriteLine($"KEY : {item.Key}");
                foreach (var word in item)
                {
                    Console.WriteLine(word);
                }
            }
            */
            #endregion

            #endregion
        }
    }
}
