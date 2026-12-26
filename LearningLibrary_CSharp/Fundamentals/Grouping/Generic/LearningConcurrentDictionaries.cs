using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Słownik bezpieczny wątkowo. Zwykły Dictionary przy równoległym zapisie może się uszkodzić.
     *  Pojedyncza metoda jest bezpieczna, ale sekwencja kilku wywołań już nie jest atomowa.
     */
    public class LearningConcurrentDictionaries : IDemo
    {
        public void Demo()
        {
            DoBasicExample();
            DoCountingExample();
            DoLazyExample();
        }

        private void DoBasicExample()
        {
            ConcurrentDictionary<string, int> dictionary = new();

            Console.WriteLine($"TryAdd: {dictionary.TryAdd("a", 1)}, again: {dictionary.TryAdd("a", 2)}");

            // Zmiana tylko wtedy, gdy obecna wartość jest równa oczekiwanej (compare-and-swap).
            Console.WriteLine($"TryUpdate 1 -> 10: {dictionary.TryUpdate("a", newValue: 10, comparisonValue: 1)}");

            Console.WriteLine($"TryRemove: {dictionary.TryRemove("a", out int removed)}, value: {removed}");
        }

        private void DoCountingExample()
        {
            ConcurrentDictionary<string, int> counts = new();

            Parallel.For(0, 1000, i =>
            {
                string key = i % 2 == 0 ? "even" : "odd";

                // ŹLE: counts[key] = counts[key] + 1; - między odczytem a zapisem może wejść inny wątek.
                counts.AddOrUpdate(key, addValue: 1, updateValueFactory: (_, current) => current + 1);
            });

            Console.WriteLine($"even: {counts["even"]}, odd: {counts["odd"]}");
        }

        private void DoLazyExample()
        {
            // Fabryka w GetOrAdd może wykonać się kilka razy (działa poza blokadą), choć zapisze się jeden wynik.
            // Lazy gwarantuje, że kosztowna operacja ruszy tylko raz.
            ConcurrentDictionary<string, Lazy<int>> cache = new();
            int calls = 0;

            Parallel.For(0, 100, _ =>
            {
                int value = cache.GetOrAdd("key", key => new Lazy<int>(() =>
                {
                    System.Threading.Interlocked.Increment(ref calls);
                    return key.Length;
                })).Value;
            });

            Console.WriteLine($"Expensive calls: {calls}");
        }
    }
}
