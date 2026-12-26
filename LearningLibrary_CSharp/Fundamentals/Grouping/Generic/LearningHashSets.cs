using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Zbiór unikalnych elementów bez gwarantowanej kolejności. Add, Remove i Contains: średnio O(1).
     *  List.Contains to O(n), więc przy wielu sprawdzeniach HashSet jest dużo szybszy.
     *  SortedSet to wersja posortowana, z operacjami O(log n).
     */
    public class LearningHashSets : IDemo
    {
        public void Demo()
        {
            DoBasicExample();
            DoSetOperationsExample();
            DoDuplicatesExample();
            DoSortedSetExample();
        }

        private void DoBasicExample()
        {
            HashSet<string> set = new(StringComparer.OrdinalIgnoreCase);
            Console.WriteLine($"Add a: {set.Add("a")}, add A: {set.Add("A")}"); // false zamiast wyjątku
            Console.WriteLine($"Count: {set.Count}, contains: {set.Contains("A")}, removed: {set.Remove("a")}");
        }

        private void DoSetOperationsExample()
        {
            int[] other = { 3, 4 };

            // W przeciwieństwie do LINQ te metody zmieniają zbiór, na którym je wywołano.
            HashSet<int> union = new() { 1, 2, 3 };
            union.UnionWith(other);
            HashSet<int> intersection = new() { 1, 2, 3 };
            intersection.IntersectWith(other);
            HashSet<int> difference = new() { 1, 2, 3 };
            difference.ExceptWith(other);

            Console.WriteLine($"Union: {Format(union)}, intersection: {Format(intersection)}, difference: {Format(difference)}");
            Console.WriteLine($"Subset: {intersection.IsSubsetOf(union)}, equal: {union.SetEquals(new[] { 4, 3, 2, 1 })}");
        }

        private string Format(IEnumerable<int> numbers) => string.Join(" ", numbers.OrderBy(number => number));

        private void DoDuplicatesExample()
        {
            HashSet<int> seen = new();
            IEnumerable<int> duplicates = new[] { 1, 2, 1, 3, 2 }.Where(number => !seen.Add(number));
            Console.WriteLine($"Duplicates: {string.Join(", ", duplicates)}");
        }

        private void DoSortedSetExample()
        {
            SortedSet<int> sorted = new() { 5, 1, 3, 1 };
            Console.WriteLine($"Sorted: {string.Join(", ", sorted)}, min: {sorted.Min}, max: {sorted.Max}");
            Console.WriteLine($"Between 2 and 5: {string.Join(", ", sorted.GetViewBetween(2, 5))}");
        }
    }
}
