using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Słownik posortowany po kluczu, zbudowany na zbalansowanym drzewie.
     *
     *                      szukanie    wstawianie                  pamięć
     *  Dictionary          O(1)        O(1)                        średnia, brak gwarancji kolejności
     *  SortedDictionary    O(log n)    O(log n)                    największa (węzły drzewa)
     *  SortedList          O(log n)    O(n), na końcu O(log n)     najmniejsza (dwie tablice), dostęp po indeksie
     */
    public class LearningSortedDictionaries : IDemo
    {
        public void Demo()
        {
            DoBasicExample();
            DoCustomComparerExample();
        }

        private void DoBasicExample()
        {
            SortedDictionary<int, string> dictionary = new()
            {
                [3] = "three",
                [1] = "one",
                [2] = "two"
            };

            // Kolejność dodawania nie ma znaczenia.
            foreach (KeyValuePair<int, string> pair in dictionary)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }

            if (!dictionary.TryGetValue(4, out _))
            {
                Console.WriteLine("Key 4 not found");
            }
        }

        private void DoCustomComparerExample()
        {
            // Komparator decyduje o kolejności ORAZ o tym, które klucze są równe.
            SortedDictionary<string, int> dictionary = new(StringComparer.OrdinalIgnoreCase)
            {
                ["b"] = 1,
                ["A"] = 2
            };
            dictionary["B"] = 3; // nadpisuje "b"

            Console.WriteLine(string.Join(", ", dictionary));

            SortedDictionary<int, string> descending = new(Comparer<int>.Create((x, y) => y.CompareTo(x)))
            {
                [1] = "one",
                [2] = "two"
            };
            Console.WriteLine(string.Join(", ", descending));
        }
    }
}
