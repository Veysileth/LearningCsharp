using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearningCsharpLibrary.Fundamentals.Grouping;

namespace LearningCsharpLibrary.Fundamentals.Classes
{
    public class LearningClasses : IDemo
    {
        private string _Name = "";
        public string Name { get { return _Name; } set { _Name = value; } }

        private int _Number;

        public int Number
        {
            get { return _Number; }
            set { _Number = value; }
        }

        public LearningClasses(string name, int number)
        {
            _Name = name;
            _Number = number;
        }

        // Łańcuch konstruktorów - this(...) wywołuje inny konstruktor tej samej klasy.
        public LearningClasses() : this("default", 0)
        {
        }

        public void Demo()
        {
            LearningClasses first = new("name", 1);
            LearningClasses second = new("name", 1);
            Console.WriteLine(first);
            Console.WriteLine($"Equals: {first.Equals(second)}, ReferenceEquals: {ReferenceEquals(first, second)}");

            LearningMethods methods = first;                 // operator implicit - bez rzutowania
            LearningArrays arrays = (LearningArrays)first;   // operator explicit - wymaga rzutowania
            Console.WriteLine($"{methods.GetType().Name}, {arrays.GetType().Name}");

            DoValueAndReferenceTypesExample();
            DoRecordExample();
            DoPropertiesExample();
        }

        private void DoValueAndReferenceTypesExample()
        {
            // Klasa: przypisanie kopiuje referencję. Struktura: przypisanie kopiuje całą wartość.
            LearningClasses reference = new("a", 1);
            LearningClasses sameObject = reference;
            sameObject.Number = 100;

            PointStruct value = new() { X = 1 };
            PointStruct copy = value;
            copy.X = 100;

            Console.WriteLine($"Class: {reference.Number}, struct: {value.X}");

            // Boxing - opakowanie wartości w obiekt na stercie (kopia), unboxing - rozpakowanie.
            int number = 1;
            object boxed = number;
            number = 2;
            Console.WriteLine($"Boxed: {(int)boxed}, number: {number}");
        }

        private void DoRecordExample()
        {
            // Rekord (C# 9) to klasa z równością po wartościach, czytelnym ToString i wyrażeniem with.
            PersonRecord person = new("John", 20);
            PersonRecord older = person with { Age = 21 };
            Console.WriteLine($"{older}, equal by value: {person == new PersonRecord("John", 20)}");
        }

        private void DoPropertiesExample()
        {
            Account account = new() { Owner = "John" };
            // account.Owner = "Jane"; - nie skompiluje się, init pozwala ustawić wartość tylko przy tworzeniu
            account.Deposit(100);
            Console.WriteLine($"{account.Owner}: {account.Balance}, empty: {account.IsEmpty}");
        }

        private struct PointStruct
        {
            public int X;
        }

        private record PersonRecord(string Name, int Age);

        private class Account
        {
            public string Owner { get; init; }
            public decimal Balance { get; private set; } // hermetyzacja - zmiana tylko przez Deposit
            public bool IsEmpty => Balance == 0;         // właściwość wyliczana

            public void Deposit(decimal amount)
            {
                if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
                Balance += amount;
            }
        }

        // Finalizator uruchamia GC w nieokreślonym momencie (albo wcale). Do zwalniania zasobów służy IDisposable.
        ~LearningClasses()
        {
            //finalizator
            Console.WriteLine("Learning Class Finalized");
        }

        // Equals i GetHashCode nadpisuje się zawsze razem.
        public override bool Equals(object obj)
        {
            return obj is LearningClasses other && other._Name == _Name && other._Number == _Number;
        }

        public override int GetHashCode()
        {
            int hashCode = _Name.GetHashCode();
            hashCode ^= _Number.GetHashCode();
            return hashCode;
        }

        public override string ToString()
        {
            return $"Class with name: \"{_Name}\" and assigned number: \"{_Number}\"";
        }

        public static implicit operator LearningMethods(LearningClasses learningClass)
        {
            return new LearningMethods();
        }

        public static explicit operator LearningArrays(LearningClasses learningClass)
        {
            return new LearningArrays();
        }
    }
}