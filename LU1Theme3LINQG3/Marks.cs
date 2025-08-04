using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LU1Theme3LINQG3
{
    internal class Marks
    {
        List<int> list = new List<int>() { 30, 40, 20, 60, 89, 56, 30, 99 };
        List<int> list2 = new List<int>() { 100, 30, 69, 89, 56, 30, 99 };
        public Marks()
        {
            


            //List of numbers
            var numbers = list.ToList();
            Console.WriteLine($"All numbers {string.Join(",", numbers)}");

            //ordered in ascending
            var orderAscending = list.OrderBy(x => x).ToList();
            Console.WriteLine($"ordered in ascending {string.Join(",", orderAscending)}");

            //ordered in descending
            var orderDesc = list.OrderByDescending(x => x).ToList();
            Console.WriteLine($"ordered in desc {string.Join(",", orderDesc)}");

            //failed, means they less than 50
            var failed = list.Where(x => x < 50).ToList();
            Console.WriteLine($"failed marks {string.Join(",", failed)}");

            //passed, means they more than 50
            var passed = list.Where(x => x > 50).ToList();
            Console.WriteLine($"passed marks {string.Join(",", passed)}");


            //maximum mark
            var highestMark = list.Max(x => x);
            Console.WriteLine($"Highest mark {highestMark}");

            //without linq
            int max = 0;
            foreach (var number in list)
            {
                if (max < number)
                    max = number;
            }
            Console.WriteLine($"Highest mark without LINQ {max}");
            //lowest mark
            var lowestMark = list.Min(x => x);
            Console.WriteLine($"Lowest mark {lowestMark}");

            //Average mark
            var averageMark = list.Average(x => x);
            Console.WriteLine($"Average mark {averageMark}");

            //All combined  numbers
            var combined = list.Union(list2).ToList();
            Console.WriteLine($"Combined numbers {string.Join(",", combined)}");

            //All combined  numbers
            var intersect = list.Intersect(list2).ToList();
            Console.WriteLine($"Intersect numbers {string.Join(",", intersect)}");

        }

    }
}
