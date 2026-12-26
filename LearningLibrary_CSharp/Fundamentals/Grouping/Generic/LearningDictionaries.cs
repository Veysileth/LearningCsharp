using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Kolekcja par klucz-wartość oparta na tablicy haszującej. Dodawanie, szukanie i usuwanie: średnio O(1).
     *  Klucze muszą być unikalne i różne od null. Kolejność elementów nie jest gwarantowana.
     */
    public class LearningDictionaries : IDemo
    {
        private Dictionary<string, string> dictionary = new();

        public void Demo()
        {
            dictionary.Add("key", "value");

            try
            {
                dictionary.Add("key", "value");
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"An element with Key = 'key' already exists");
            }

            DoReadingExample();
            DoIteratingExample();
            DoCountingExample();
            DoCustomKeyExample();
        }

        private void DoReadingExample()
        {
            dictionary["key"] = "new value";   // indekser nadpisuje...
            dictionary["key2"] = "value2";     // ...lub dodaje

            try
            {
                _ = dictionary["missing"];     // odczyt brakującego klucza rzuca wyjątek
            }
            catch (KeyNotFoundException e)
            {
                Console.WriteLine(e.GetType().Name);
            }

            // Jedno wyszukiwanie zamiast dwóch (ContainsKey + indekser).
            if (dictionary.TryGetValue("key", out string value))
            {
                Console.WriteLine($"key: {value}");
            }

            Console.WriteLine($"TryAdd existing: {dictionary.TryAdd("key", "x")}, Remove: {dictionary.Remove("key2")}");
        }

        private void DoIteratingExample()
        {
            foreach ((string key, string value) in dictionary)
            {
                Console.WriteLine($"{key} = {value}");
            }
            Console.WriteLine($"Keys: {dictionary.Keys.Count}, values: {dictionary.Values.Count}");
        }

        private void DoCountingExample()
        {
            Dictionary<char, int> counts = new();
            foreach (char letter in "banana")
            {
                counts[letter] = counts.GetValueOrDefault(letter) + 1;
            }
            Console.WriteLine($"a: {counts['a']}, n: {counts['n']}, b: {counts['b']}");
        }

        private void DoCustomKeyExample()
        {
            // Klasa jako klucz jest domyślnie porównywana przez referencję.
            Dictionary<ClassKey, string> byReference = new() { [new ClassKey { Id = 1 }] = "value" };
            Console.WriteLine($"Class key found: {byReference.ContainsKey(new ClassKey { Id = 1 })}");

            // Klucz potrzebuje spójnych Equals i GetHashCode - rekord generuje je sam.
            // Klucz nie powinien się zmieniać po dodaniu, bo zmieni się jego hash i nie da się go odnaleźć.
            Dictionary<RecordKey, string> byValue = new() { [new RecordKey(1)] = "value" };
            Console.WriteLine($"Record key found: {byValue.ContainsKey(new RecordKey(1))}");

            Dictionary<string, int> ignoreCase = new(StringComparer.OrdinalIgnoreCase) { ["Key"] = 1 };
            Console.WriteLine($"Ignore case: {ignoreCase.ContainsKey("KEY")}");
        }

        private class ClassKey
        {
            public int Id { get; set; }
        }

        private record RecordKey(int Id);
    }
}
