using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Typy generyczne: jeden kod dla wielu typów, z kontrolą typów w czasie kompilacji i bez boxingu.
     */
    public class LearningGenericTypes : IDemo
    {
        private T[] CreateArray<T>(T first, T second)
        {
            return new T[] { first, second };
        }

        private void MultipleGenerics<T1, T2>(T1 first, T2 second)
        {
            Console.WriteLine($"{typeof(T1).Name}, {typeof(T2).Name}");
        }

        public void Demo()
        {
            DoTypeInferenceExample();
            DoConstraintsExample();
            DoDefaultExample();
            DoStaticFieldExample();
            DoVarianceExample();
        }

        private void DoTypeInferenceExample()
        {
            int[] numbers = CreateArray(1, 2);                  // T wywnioskowane z argumentów
            object[] objects = CreateArray<object>(1, "a");     // T podane jawnie
            Console.WriteLine($"{numbers.Length}, {objects.Length}");

            MultipleGenerics(1, "a");
        }

        private void DoConstraintsExample()
        {
            MyClass<LearningInterfaces> withInterface = new() { value = new LearningInterfaces { Name = "name" } };
            MyClass2<string> withReferenceType = new() { value = "text" };
            MyClass3<int> withConstructor = new() { value = new int() };
            MyClass4<LearningInterfaces> withAll = new() { value = new LearningInterfaces() };
            Console.WriteLine($"{withInterface.value.Name}, {withReferenceType.value}, {withConstructor.value}, {withAll.value.Name is null}");

            // Ograniczenie IComparable<T> pozwala wywołać CompareTo.
            Console.WriteLine($"Max: {Max(1, 2)}, {Max("a", "b")}");
            Console.WriteLine($"Create: {Create<List<int>>().Count}");
        }

        private T Max<T>(T first, T second) where T : IComparable<T>
        {
            return first.CompareTo(second) >= 0 ? first : second;
        }

        // new() wymaga publicznego konstruktora bez parametrów i musi być ostatnim ograniczeniem.
        private T Create<T>() where T : new() => new T();

        private void DoDefaultExample()
        {
            Console.WriteLine($"int: {GetDefault<int>()}, bool: {GetDefault<bool>()}, string is null: {GetDefault<string>() is null}");
        }

        private T GetDefault<T>() => default;

        private void DoStaticFieldExample()
        {
            // Każdy zamknięty typ (Counter<int>, Counter<string>) ma własne pola statyczne.
            Counter<int>.Count++;
            Counter<int>.Count++;
            Counter<string>.Count++;
            Console.WriteLine($"int: {Counter<int>.Count}, string: {Counter<string>.Count}");
            Counter<int>.Count = Counter<string>.Count = 0;
        }

        private void DoVarianceExample()
        {
            // Kowariancja (out T): producent konkretnego typu może udawać producenta typu ogólnego.
            IProducer<object> producer = new TextProducer();
            Console.WriteLine($"Produced: {producer.Produce()}");

            // Kontrawariancja (in T): konsument typu ogólnego może udawać konsumenta typu konkretnego.
            IConsumer<string> consumer = new ObjectConsumer();
            consumer.Consume("text");

            // Klasy są inwariantne: List<object> list = new List<string>(); się nie skompiluje,
            // bo do listy napisów dałoby się wtedy dodać liczbę. Wariancja nie działa też dla typów wartościowych.
        }

        private interface IProducer<out T>
        {
            T Produce();
        }

        private interface IConsumer<in T>
        {
            void Consume(T item);
        }

        private class TextProducer : IProducer<string>
        {
            public string Produce() => "text";
        }

        private class ObjectConsumer : IConsumer<object>
        {
            public void Consume(object item) => Console.WriteLine($"Consumed: {item}");
        }

        private static class Counter<T>
        {
            public static int Count;
        }

        // Typ musi implementować interfejs.
        private class MyClass<T> where T : ITestableInterface
        {
            public T value;
        }

        // Typ referencyjny (dla wartościowych: struct).
        private class MyClass2<T> where T : class
        {
            public T value;
        }

        // Typ z publicznym konstruktorem bez parametrów.
        private class MyClass3<T> where T : new()
        {
            public T value;
        }

        // Wszystkie ograniczenia naraz.
        private class MyClass4<T> where T : class, ITestableInterface, new()
        {
            public T value;
        }
    }
}
