using System.Diagnostics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Assignment01LINQC_.Data.ListGenerators;

namespace Assignment01LINQC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Restriction Operators 
            // 1.Find all products that are out of stock. 
            var product = ProductList.Where(p => p.UnitsInStock == 0);
            foreach(var p in product)
                 Console.WriteLine(p);

            // 2.Find all products that are in stock and cost more than 3.00 per unit.
            var product1 = ProductList.Where(p=> p.UnitsInStock > 0 && p.UnitPrice > 3);
            foreach(var p in product1)
                Console.WriteLine(p);

            // 3.Returns digits whose name is shorter than their value. 
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var res = Arr.Where((p, i) => p.Length < i);
            foreach (var p in res)
                Console.WriteLine(p);

            #endregion

            #region LINQ - Element Operators 
            // 1.Get first Product out of Stock
            var FirstProd = ProductList.FirstOrDefault(p => p.UnitsInStock > 0);
            Console.WriteLine(FirstProd);

            // 2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            var FirstPriceMore1000 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(FirstPriceMore1000?.ProductName ?? "Null");

            // 3.Retrieve the second number greater than 5
            int[] IntArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var SecondNum = IntArr.Where(x => x > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(SecondNum);

            #endregion

            #region LINQ - Aggregate Operators
            // 1.Uses Count to get the number of odd numbers in the array
            int[] ArrInt = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var oddNum = ArrInt.Count(x => x % 2 == 1);
            Console.WriteLine(oddNum);

            // 2.Return a list of customers and how many orders each has. 
            var customOrder = CustomerList.GroupBy(c => c.Orders).Select(c => new { CUstomers = c.Key , Count = c.Count() });
            foreach (var order in customOrder)
                Console.WriteLine(order);

            // 3.Return a list of categories and how many products each has
            var ProdCateg = product.GroupBy(p => p.Category).Select(p => new {Category = p.Key , Count = p.Count() });
            foreach(var p in ProdCateg)
                Console.WriteLine(p);

            // 4.Get the total of the numbers in an array. 
            int[] ArrInt1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            Console.WriteLine(ArrInt1.Sum());

            // 5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            // 6.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            // 7.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            // 8.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            #endregion

            #region LINQ - Ordering Operators 
            // 1.Sort a list of products by name
            var nameSorting = ProductList.OrderBy(p => p.ProductName);
            foreach( var p in nameSorting)
                Console.WriteLine(p);

            // 2.Uses a custom comparer to do a case -insensitive sort of the words in an array. 
            // string[] Arrr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
           

            // 3.Sort a list of products by units in stock from highest to lowest.
            var sortDesc = ProductList.OrderByDescending(p => p.UnitsInStock);
            foreach(var p in sortDesc)
                Console.WriteLine(p);

            // 4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            string[] Arr2 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var digitsSorted = Arr2.OrderBy(d => d.Length).ThenBy(d => d);
            foreach (var d in digitsSorted)
                Console.WriteLine(d);

            // 5.Sort first by-word length and then by a case -insensitive sort of the words in an array. 
            // string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            // 6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            var productSorting = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach (var p in productSorting)
                Console.WriteLine(p);
            
            // 7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array. 
            // string[] Arr4 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            
            // 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            string[] Arr5 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var AllDigitsWithI = Arr5.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            foreach (var d in AllDigitsWithI)
                Console.WriteLine(d);

            #endregion

            #region LINQ – Transformation Operators 
            // 1.Return a sequence of just the names of a list of products.
            var ProdName = ProductList.Select(p => p.ProductName);
            foreach(var name in ProdName)
                Console.WriteLine(name);

            // 2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry"};
            var newSeq = words.Select(p => new {LowerCase = p.ToLower() , UpperCase = p.ToUpper() });
            foreach (var w in newSeq)
                Console.WriteLine(w);

            // 3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            var prop = ProductList.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            foreach (var p in prop)
                Console.WriteLine(p);

            // 4.Determine if the value of int in an array match their position in the array. 
            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result = Arr1.Where((p, i) => p == i);
            // Result
            foreach(var i in result)
                Console.WriteLine(i);

            // 5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
             int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
             int[] numbersB = { 1, 3, 5, 7, 8 };
            var pairs = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new {a , b};
            // Result
            foreach(var p in pairs)
                Console.WriteLine(p);

            // 6.Select all orders where the order total is less than 500.00.
            var allOrders = CustomerList.SelectMany(c => c.Orders).Where(c => c.Total < 500);
            foreach (var order in allOrders)
                Console.WriteLine(order);
            Console.WriteLine("===================================================================");
            // 7.Select all orders where the order was made in 1998 or later. 
            var allOrd = CustomerList.SelectMany(c => c.Orders).Where(c => c.OrderDate.Year >= 1998);
            foreach (var order in allOrd)
                Console.WriteLine(order);

            #endregion

        }
    }
}
