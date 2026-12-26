using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Tuple       - klasa (typ referencyjny), niemodyfikowalna, pola Item1, Item2...
     *  ValueTuple  - struktura (typ wartościowy), modyfikowalna, pola można nazwać. Dziś używa się głównie jej.
     */
    public class LearningTuples : IDemo
    {
        public void Demo()
        {
            Tuple<int, string> typicalTuple = new (1, "a");
            var methodTuple = Tuple.Create(1, "a");
            Console.WriteLine($"{typicalTuple.Item1}, {methodTuple.Item2}");

            DoValueTupleExample();
            DoDeconstructionExample();
            DoEqualityExample();
            DoDictionaryKeyExample();
        }

        private void DoValueTupleExample()
        {
            (int Id, string Name) user = (1, "John");
            user.Name = "Jane";
            Console.WriteLine($"{user.Id}: {user.Name}, Item2: {user.Item2}"); // nazwy to tylko aliasy na ItemN

            // Nazwy mogą zostać wywnioskowane ze zmiennych.
            int age = 20;
            string city = "Warsaw";
            var person = (age, city);
            Console.WriteLine($"{person.age}, {person.city}");
        }

        private void DoDeconstructionExample()
        {
            // Kilka zwracanych wartości bez parametrów out.
            (int min, int max) = GetMinMax(new[] { 3, 1, 2 });
            Console.WriteLine($"Min: {min}, max: {max}");

            (_, int onlyMax) = GetMinMax(new[] { 5, 6 }); // pominięcie wartości
            Console.WriteLine($"Only max: {onlyMax}");

            // Zamiana zmiennych bez zmiennej tymczasowej.
            (min, max) = (max, min);
            Console.WriteLine($"Swapped: {min}, {max}");

            // Własny typ też można dekonstruować, jeśli ma metodę Deconstruct.
            (int x, int y) = new Point { X = 1, Y = 2 };
            Console.WriteLine($"Point: {x}, {y}");
        }

        private (int Min, int Max) GetMinMax(IEnumerable<int> numbers)
        {
            return (numbers.Min(), numbers.Max());
        }

        private void DoEqualityExample()
        {
            // ValueTuple: == porównuje wartości, nazwy pól nie mają znaczenia.
            Console.WriteLine($"ValueTuple ==: {(1, "a") == (1, "a")}");

            // Tuple: == porównuje referencje, a dopiero Equals wartości.
            Tuple<int, string> first = new(1, "a");
            Tuple<int, string> second = new(1, "a");
            Console.WriteLine($"Tuple ==: {first == second}, Equals: {first.Equals(second)}");
        }

        private void DoDictionaryKeyExample()
        {
            // Krotka świetnie nadaje się na klucz złożony.
            Dictionary<(int Row, int Column), string> board = new()
            {
                [(0, 0)] = "X",
                [(1, 1)] = "O"
            };
            Console.WriteLine($"Board (1, 1): {board[(1, 1)]}");
        }

        private class Point
        {
            public int X { get; set; }
            public int Y { get; set; }

            public void Deconstruct(out int x, out int y)
            {
                x = X;
                y = Y;
            }
        }
    }
}
