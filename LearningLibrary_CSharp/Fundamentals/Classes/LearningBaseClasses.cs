using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearningCsharpLibrary.Fundamentals.Classes.Utensils;

namespace LearningCsharpLibrary.Fundamentals.Classes
{
    public class LearningBaseClasses : DerivativeClass, IDemo, INotable
    {
        public string Note { get; } = "represent an \"is -a\" relationship. E.g. a dog or a cat \"is-a\" pet. This relationship always represents the (single) purpose of the class (in conjunction with the \"single responsibility principle\").";

        public LearningBaseClasses(int id, string name) : base(id, name)
        {
        }

        private void LearningAs()
        {
            var asValue = this as DerivativeClass;
            Console.WriteLine($"as: {asValue is not null}");

            // as zwraca null, gdy typ nie pasuje, a rzutowanie rzuca wyjątek.
            object text = "text";
            Console.WriteLine($"as with wrong type is null: {text as DerivativeClass is null}");
            try
            {
                _ = (DerivativeClass)text;
            }
            catch (InvalidCastException e)
            {
                Console.WriteLine(e.GetType().Name);
            }
        }

        private void LearningIs()
        {
            if (this is IDemo) { Console.WriteLine("is IDemo"); }
        }

        private void LearningIsWithPattern()
        {
            if (this is IDemo demo && demo.ToString() == "test") { }

            string test = "";
            if (test is string)

                switch (this)
                {
                    case DerivativeClass derivativeClass when derivativeClass.Id == 1:
                        Console.WriteLine("DerivativeClass with Id 1");

                        break;
                }
        }

        public void Demo()
        {
            LearningAs();
            LearningIs();
            LearningIsWithPattern();
            DoOverrideAndNewExample();
            DoConstructorOrderExample();
        }

        private void DoOverrideAndNewExample()
        {
            Dog dog = new();
            Animal animal = dog; // ten sam obiekt, inny typ zmiennej

            // override - decyduje typ OBIEKTU (polimorfizm).
            Console.WriteLine($"override: {dog.Speak()}, {animal.Speak()}");

            // new - ukrywa metodę bazową, więc decyduje typ ZMIENNEJ. Zwykle to błąd projektowy.
            Console.WriteLine($"new: {dog.Describe()}, {animal.Describe()}");
        }

        private void DoConstructorOrderExample()
        {
            // Najpierw konstruktor klasy bazowej, potem pochodnej.
            _ = new Puppy();
        }

        private class Animal
        {
            public Animal() => Console.WriteLine("Animal constructor");

            public virtual string Speak() => "...";

            public string Describe() => "animal";
        }

        private class Dog : Animal
        {
            public override string Speak() => "Woof";

            public new string Describe() => "dog";
        }

        private class Puppy : Dog
        {
            public Puppy() => Console.WriteLine("Puppy constructor");

            // base - wywołanie wersji z klasy bazowej, sealed - dalej nie można już nadpisać.
            public sealed override string Speak() => base.Speak() + " (quietly)";
        }
    }
}