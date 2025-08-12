using System.Collections;

namespace TaskOnLinq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string> { "Ahmed", "Ali", "Mona", "Sara", "Omar", "Samir", "Salma", "Mostafa" };
             List<int> numbers = new List<int> { 10, 3, 7, 15, 22, 5, 8, 30 };
            #region Filteration :
            //// names starts with S
            //var namesStartingWithS = names.Where(n => n.StartsWith("S")).ToList();
            //namesStartingWithS.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-',50));

            //// numbers bigger than 10.
            //var numbersGreaterThan10 = numbers.Where(n => n > 10).ToList();
            //numbersGreaterThan10.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));
            #endregion

            #region Element.
            //// first name in the list.
            //var firstName = names.First();
            //Console.WriteLine($"First name: {firstName}");
            //Console.WriteLine(new string('-', 50));

            //// last num in the list of numbers.
            //var lastNumber = numbers.Last();
            //Console.WriteLine($"Last number: {lastNumber}");
            //Console.WriteLine(new string('-', 50));

            //// first number bigger than 20 (if not exist ) -> 0
            //var firstGreaterThan20 = numbers.FirstOrDefault(n => n > 20);
            //Console.WriteLine($"First number > 20: {firstGreaterThan20}");
            #endregion

            #region Casting.
             ArrayList mixedNumbers = new ArrayList() {1,2.5,3,4.75,5 };
            //// Cast all elements to double using OfType<T>()
            /// i don't use Cast<T>() because if he find element he can't cast directly it will throw excepion.
            var doubles = mixedNumbers.OfType<double>().ToList();
            doubles.ForEach(d => Console.WriteLine(d));
            Console.WriteLine(new string('-',50));

            #endregion

            #region Generation
            // Generate sequence from the first 5 even numbers using Enumerable.Range
            //var evenNumbers = Enumerable.Range(1, 5).Select(x => x * 2).ToList();                    
            //evenNumbers.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));

            #endregion

            #region Ordering
            //// Sort names in ascending order
            //var sortedNamesAscending = names.OrderBy(n => n).ToList();
            //sortedNamesAscending.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));

            //// Sort numbers in descending order
            //var sortedNumbersDescending = numbers.OrderByDescending(n => n).ToList();
            //sortedNumbersDescending.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));
            #endregion
        }
    }
}
