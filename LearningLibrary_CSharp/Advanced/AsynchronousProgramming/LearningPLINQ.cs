using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming
{
    /*
     *  PLINQ - LINQ to Objects wykonywany równolegle na wielu rdzeniach.
     *  Opłaca się przy dużej liczbie elementów lub kosztownych obliczeniach na każdym z nich.
     *  Przy małych kolekcjach narzut podziału pracy jest większy niż zysk. Nie nadaje się do I/O.
     */
    public class LearningPLINQ : IDemo
    {
        public void Demo()
        {
            DoAsParallelExample();
            DoOrderingExample();
            DoOptionsExample();
            DoAggregateExample();
            DoForAllExample();
            DoExceptionExample();
            DoCancellationExample();
        }

        private void DoAsParallelExample()
        {
            List<string> list = new() { "a", "b"};
            _ = list.AsParallel().Select(prop => prop.Length > 0); // samo zapytanie, jeszcze nic nie wykonuje

            int primes = Enumerable.Range(2, 100_000).AsParallel().Count(IsPrime);
            Console.WriteLine($"Primes: {primes}");
        }

        private bool IsPrime(int number)
        {
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0) return false;
            }
            return number > 1;
        }

        private void DoOrderingExample()
        {
            // Domyślnie kolejność wyników nie jest gwarantowana. AsOrdered ją przywraca kosztem wydajności.
            int[] ordered = Enumerable.Range(1, 10).AsParallel().AsOrdered().Select(number => number * 2).ToArray();
            Console.WriteLine($"Ordered: {string.Join(", ", ordered)}");
        }

        private void DoOptionsExample()
        {
            int sum = Enumerable.Range(1, 100)
                .AsParallel()
                .WithDegreeOfParallelism(2) // najwyżej 2 zadania naraz
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism) // PLINQ sam mógłby wybrać tryb sekwencyjny
                .Sum();
            Console.WriteLine($"Sum: {sum}");
        }

        private void DoAggregateExample()
        {
            // Każdy wątek liczy własną sumę częściową, na końcu sumy są łączone - bez blokad.
            long sumOfSquares = Enumerable.Range(1, 1000).AsParallel().Aggregate(
                seedFactory: () => 0L,
                updateAccumulatorFunc: (partial, number) => partial + number * number,
                combineAccumulatorsFunc: (first, second) => first + second,
                resultSelector: total => total);
            Console.WriteLine($"Sum of squares: {sumOfSquares}");
        }

        private void DoForAllExample()
        {
            // ForAll działa od razu na wątkach roboczych, a foreach najpierw scala wyniki w jednym wątku.
            // Kod w środku musi być bezpieczny wątkowo.
            int count = 0;
            Enumerable.Range(1, 1000).AsParallel().ForAll(_ => Interlocked.Increment(ref count));
            Console.WriteLine($"ForAll: {count}");
        }

        private void DoExceptionExample()
        {
            try
            {
                _ = new[] { 1, 0, 2 }.AsParallel().Select(number => 10 / number).ToArray();
            }
            catch (AggregateException e) // kilka wątków może rzucić wyjątek jednocześnie
            {
                Console.WriteLine($"{e.GetType().Name}: {e.InnerExceptions[0].GetType().Name}");
            }
        }

        private void DoCancellationExample()
        {
            using CancellationTokenSource source = new();
            source.Cancel();
            try
            {
                _ = Enumerable.Range(1, 1000).AsParallel().WithCancellation(source.Token).ToArray();
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Canceled");
            }
        }
    }
}