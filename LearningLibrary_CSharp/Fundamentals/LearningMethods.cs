using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    public class LearningMethods : IDemo
    {
        public LearningMethods()
        {
            //ctor
            SimpleMethod("stringarg");
            int returnedInteger = SimpleMethodWithReturnIntegerValue();
        }

        public void Demo()
        {
            DoPassingExample();
            DoRefOutInExample();
            DoOptionalAndNamedExample();
            DoParamsExample();
            DoOverloadingExample();
            DoLocalFunctionExample();
        }

        private void SimpleMethod(string stringArg)
        {
        }

        private int SimpleMethodWithReturnIntegerValue()
        {
            return 0;
        }

        private void DoPassingExample()
        {
            // Domyślnie argumenty są przekazywane przez wartość, czyli kopiowane.
            int number = 1;
            ChangeNumber(number);
            Console.WriteLine($"Number: {number}");

            // Dla typu referencyjnego kopiowana jest referencja: obiekt jest wspólny, zmienna nie.
            List<int> list = new() { 1 };
            ChangeList(list);
            Console.WriteLine($"List: {string.Join(", ", list)}");
        }

        private void ChangeNumber(int number) => number = 100;

        private void ChangeList(List<int> list)
        {
            list.Add(2);            // widoczne na zewnątrz
            list = new List<int>(); // zmienia tylko lokalną kopię referencji
            list.Add(3);
        }

        private void DoRefOutInExample()
        {
            // ref - odczyt i zapis, zmienna musi być zainicjalizowana.
            int number = 1;
            AddOne(ref number);
            Console.WriteLine($"ref: {number}");

            // out - metoda musi przypisać wartość przed powrotem.
            if (TryDivide(10, 2, out int result))
            {
                Console.WriteLine($"out: {result}");
            }
            Console.WriteLine($"Divide by zero: {TryDivide(1, 0, out _)}");

            // in - przez referencję, tylko do odczytu. Przydatne dla dużych struktur.
            Console.WriteLine($"in: {GetYear(DateTime.UnixEpoch)}");
        }

        private void AddOne(ref int number) => number++;

        private bool TryDivide(int a, int b, out int result)
        {
            result = b == 0 ? 0 : a / b;
            return b != 0;
        }

        private int GetYear(in DateTime date) => date.Year;

        private void DoOptionalAndNamedExample()
        {
            Console.WriteLine(Format("text"));
            Console.WriteLine(Format("text", upper: true));
            Console.WriteLine(Format(suffix: "?", text: "text")); // nazwane - dowolna kolejność
        }

        // Wartość domyślna musi być znana w czasie kompilacji.
        private string Format(string text, bool upper = false, string suffix = "!")
        {
            return (upper ? text.ToUpper() : text) + suffix;
        }

        private void DoParamsExample()
        {
            Console.WriteLine($"{Sum()}, {Sum(1, 2, 3)}, {Sum(new[] { 4, 5 })}");
        }

        // params musi być ostatnim parametrem.
        private int Sum(params int[] numbers) => numbers.Sum();

        private void DoOverloadingExample()
        {
            // Przeciążenie wybiera kompilator na podstawie typów argumentów. Sam typ zwracany nie wystarczy.
            Console.WriteLine($"{Describe(1)}, {Describe("a")}, {Describe(1.5)}");
        }

        private string Describe(int value) => "int";

        private string Describe(string value) => "string";

        private string Describe(object value) => "object";

        private void DoLocalFunctionExample()
        {
            Console.WriteLine($"5! = {Factorial(5)}");

            // Funkcja lokalna jest widoczna tylko w tej metodzie i może być rekurencyjna.
            static int Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
        }
    }
}
