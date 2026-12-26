using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Dwie posortowane tablice: kluczy i wartości.
     *  Mniej pamięci niż SortedDictionary i dostęp po indeksie, ale wstawianie w środek to O(n).
     *  Dobry wybór, gdy dane ładujemy raz, a potem głównie czytamy.
     */
    public class LearningSortedLists : IDemo
    {
        public void Demo()
        {
            SortedList<string, User> sortedList = new();
            sortedList.Add("a", new User() { Age = 1, Name = "Name1" });
            sortedList.Add("b", new User() { Age = 2, Name = "Name2" });
            sortedList.Add("c", new User() { Age = 3, Name = "Name3" });

            // Kolejność wynika z klucza, a nie z kolejności dodawania.
            sortedList.Add("Aa", new User() { Age = 4, Name = "Name4" });
            foreach (KeyValuePair<string, User> pair in sortedList)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value.Name}, {pair.Value.Age}");
            }

            // Dostęp po indeksie - tego SortedDictionary nie potrafi.
            Console.WriteLine($"First key: {sortedList.Keys[0]}, first value: {sortedList.Values[0].Name}");
            Console.WriteLine($"Index of 'c': {sortedList.IndexOfKey("c")}");

            sortedList.RemoveAt(0);
            Console.WriteLine($"Contains 'a': {sortedList.ContainsKey("a")}, count: {sortedList.Count}");
        }

        public class User
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }
    }
}