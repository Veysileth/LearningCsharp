using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Lambda to anonimowa funkcja zapisana w miejscu użycia.
     *  Można ją przypisać do delegata (Action, Func, Predicate) albo do Expression<T>.
     */
    public class LearningLambda : IDemo
    {
        public void Demo()
        {
            Action<int> action = (msg) => Console.WriteLine(msg);
            Action<int> action1 = msg => Console.WriteLine(msg);
            action(1);
            action1(2);

            DoSyntaxExample();
            DoClosureExample();
            DoLoopClosureExample();
            DoStaticLambdaExample();
            DoReturningLambdaExample();
        }

        private void DoSyntaxExample()
        {
            Func<int> noParameters = () => 5;
            Func<int, int, int> add = (a, b) => a + b;      // lambda wyrażeniowa - return jest domyślny
            Func<int, int, int> max = (int a, int b) =>     // lambda blokowa - return jest wymagany
            {
                return a > b ? a : b;
            };
            Func<int, int, int> alwaysZero = (_, _) => 0;   // parametry pominięte (C# 9)

            Console.WriteLine($"{noParameters()}, {add(1, 2)}, {max(3, 4)}, {alwaysZero(5, 6)}");
        }

        private void DoClosureExample()
        {
            // Domknięcie (closure) przechwytuje ZMIENNĄ, a nie jej wartość z chwili utworzenia lambdy.
            int factor = 2;
            Func<int, int> multiply = x => x * factor;
            factor = 10;
            Console.WriteLine($"5 * factor = {multiply(5)}");
        }

        private void DoLoopClosureExample()
        {
            List<Func<int>> functions = new();

            for (int i = 0; i < 3; i++)
            {
                functions.Add(() => i); // wszystkie lambdy dzielą tę samą zmienną i
            }
            Console.WriteLine($"Shared: {string.Join(", ", functions.Select(f => f()))}");

            functions.Clear();
            for (int i = 0; i < 3; i++)
            {
                int copy = i; // nowa zmienna w każdym obiegu (foreach robi to sam)
                functions.Add(() => copy);
            }
            Console.WriteLine($"Copied: {string.Join(", ", functions.Select(f => f()))}");
        }

        private void DoStaticLambdaExample()
        {
            // static (C# 9) zabrania przechwytywania zmiennych, więc nie powstaje obiekt domknięcia.
            Func<int, int> square = static x => x * x;
            Console.WriteLine($"Square: {square(4)}");
        }

        private void DoReturningLambdaExample()
        {
            // Funkcja zwracająca funkcję - każdy licznik ma własny, prywatny stan.
            Func<int> first = CreateCounter();
            Func<int> second = CreateCounter();
            first();
            Console.WriteLine($"First: {first()}, second: {second()}");
        }

        private Func<int> CreateCounter()
        {
            int count = 0;
            return () => ++count;
        }
    }
}
