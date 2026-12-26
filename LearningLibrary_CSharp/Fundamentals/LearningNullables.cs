using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Dwie różne rzeczy o podobnym zapisie:
     *  - int?    - Nullable<int>, struktura pozwalająca typowi wartościowemu przyjąć null,
     *  - string? - nullable reference types (C# 8): tylko wskazówka dla kompilatora, w runtime nic się nie zmienia.
     *
     *  Dla całego projektu włącza się je w .csproj: <Nullable>enable</Nullable>.
     */
    public class LearningNullables : IDemo
    {
        public void Demo()
        {
            DoNullableValueTypesExample();
            DoArithmeticExample();
            DoNullOperatorsExample();
            DoNullableReferenceTypesExample();
        }

        private void DoNullableValueTypesExample()
        {
            int? number = null;
            Console.WriteLine($"HasValue: {number.HasValue}, or default: {number.GetValueOrDefault()}, or 5: {number ?? 5}");
            try
            {
                _ = number.Value;
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.GetType().Name);
            }

            number = 10;
            if (number is int value) // sprawdza i wyciąga wartość
            {
                Console.WriteLine($"Value: {value}");
            }
        }

        private void DoArithmeticExample()
        {
            int? empty = null;
            Console.WriteLine($"null + 1 is null: {empty + 1 is null}");
            Console.WriteLine($"null > 1: {empty > 1}, null <= 1: {empty <= 1}"); // każde takie porównanie daje false
        }

        private void DoNullOperatorsExample()
        {
            Person person = new() { Name = "John" };

            // ?. przerywa cały łańcuch i zwraca null. Wynikiem Length jest tu int?.
            Console.WriteLine($"City length: {person.Address?.City.Length ?? 0}");

            int[] numbers = null;
            Console.WriteLine($"First is null: {numbers?[0] is null}");

            // ??= przypisuje tylko wtedy, gdy zmienna jest null.
            person.Address ??= new Address { City = "Warsaw" };
            person.Address ??= new Address { City = "Cracow" };
            Console.WriteLine(person.Address.City);

            // ?? z throw - krótka walidacja.
            string name = person.Name ?? throw new InvalidOperationException("Name is required");
            Console.WriteLine(name);
        }

        // Włączone tylko dla tego fragmentu, bo projekt ma tę opcję wyłączoną.
    #nullable enable
        private void DoNullableReferenceTypesExample()
        {
            string? maybe = FindName(1);
            // Console.WriteLine(maybe.Length); - ostrzeżenie CS8602: możliwy null

            if (maybe is not null)
            {
                Console.WriteLine($"Length: {maybe.Length}"); // kompilator wie, że nie ma tu null
            }

            // ! wycisza ostrzeżenie, ale przed niczym nie chroni. Używaj tylko, gdy wiesz więcej niż kompilator.
            string certain = FindName(1)!;
            Console.WriteLine(certain);
            Console.WriteLine($"Missing: {FindName(2) ?? "nobody"}");
        }

        private string? FindName(int id) => id == 1 ? "John" : null;
    #nullable restore

        private class Person
        {
            public string Name { get; set; }
            public Address Address { get; set; }
        }

        private class Address
        {
            public string City { get; set; }
        }
    }
}
