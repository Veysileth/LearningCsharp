using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping
{
    /*
     *  Tablica ma stały rozmiar, jest typem referencyjnym i zajmuje ciągły obszar pamięci.
     *  Dostęp po indeksie: O(1). Szukanie: O(n), a w posortowanej (BinarySearch): O(log n).
     */
    public class LearningArrays : IDemo
    {
        public void Demo()
        {
            DoCreatingExample();
            DoIndexAndRangeExample();
            DoMultidimensionalExample();
            DoArrayMethodsExample();
            DoReferenceExample();
            DoCovarianceExample();
            DoSpanExample();
        }

        private void DoCreatingExample()
        {
            int[] zeros = new int[3];           // wypełniona wartościami domyślnymi
            int[] numbers = { 1, 2, 3 };
            string[] texts = new[] { "a", "b" }; // typ wywnioskowany z elementów

            Console.WriteLine($"{string.Join(",", zeros)} | {string.Join(",", numbers)} | {string.Join(",", texts)}");

            try
            {
                numbers[numbers.Length] = 4;    // ostatni indeks to Length - 1
            }
            catch (IndexOutOfRangeException e)
            {
                Console.WriteLine(e.GetType().Name);
            }
        }

        private void DoIndexAndRangeExample()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.WriteLine($"Last: {numbers[^1]}");

            // Początek zakresu jest włączony, koniec wyłączony. Zakres na tablicy tworzy kopię.
            int[] middle = numbers[1..4];
            Console.WriteLine($"[1..4]: {string.Join(",", middle)}");
        }

        private void DoMultidimensionalExample()
        {
            // Prostokątna: każdy wiersz ma tyle samo kolumn.
            int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };
            Console.WriteLine($"{matrix.GetLength(0)}x{matrix.GetLength(1)}, [1,2] = {matrix[1, 2]}");

            // Postrzępiona (jagged): tablica tablic, wiersze mogą mieć różne długości.
            int[][] jagged = { new[] { 1 }, new[] { 2, 3 } };
            foreach (int[] row in jagged)
            {
                Console.WriteLine($"Row length: {row.Length}");
            }
        }

        private void DoArrayMethodsExample()
        {
            int[] numbers = { 3, 1, 2 };

            Array.Sort(numbers);                // modyfikuje tablicę w miejscu
            Console.WriteLine($"BinarySearch(2): {Array.BinarySearch(numbers, 2)}"); // wymaga posortowanej tablicy
            Array.Reverse(numbers);
            Console.WriteLine($"Reversed: {string.Join(",", numbers)}, IndexOf(3): {Array.IndexOf(numbers, 3)}");

            // Resize tworzy nową tablicę i podmienia referencję.
            Array.Resize(ref numbers, 5);
            Console.WriteLine($"Resized: {string.Join(",", numbers)}");
        }

        private void DoReferenceExample()
        {
            int[] original = { 1, 2, 3 };
            int[] sameArray = original;
            int[] copy = (int[])original.Clone(); // płytka kopia

            original[0] = 100;
            Console.WriteLine($"sameArray: {sameArray[0]}, copy: {copy[0]}");
        }

        private void DoCovarianceExample()
        {
            // Tablice typów referencyjnych są kowariantne, ale zapis jest sprawdzany dopiero w runtime.
            object[] objects = new string[] { "a" };
            try
            {
                objects[0] = 1;
            }
            catch (ArrayTypeMismatchException e)
            {
                Console.WriteLine(e.GetType().Name);
            }
        }

        private void DoSpanExample()
        {
            int[] numbers = { 1, 2, 3, 4 };

            // Span to "okno" na istniejącą pamięć - w przeciwieństwie do zakresu nie kopiuje danych.
            Span<int> slice = numbers.AsSpan(1, 2);
            slice[0] = 200;
            Console.WriteLine($"Array changed by span: {string.Join(",", numbers)}");
        }
    }
}
