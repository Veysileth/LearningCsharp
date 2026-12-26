using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming.ThreadSynchronization
{
    /*
     *  Interlocked - atomowe operacje na pojedynczej zmiennej, bez blokad.
     *  count++ to trzy kroki (odczyt, dodanie, zapis), między które może wejść inny wątek.
     */
    public class LearningInterlock : IDemo
    {
        public void Demo()
        {
            DoCompareExchangeExample();
            DoCounterExample();
            DoExchangeExample();
            DoCompareExchangeLoopExample();
        }

        private void DoCompareExchangeExample()
        {
            object data = null;
            object newValue = new();

            // Podmienia data na newValue tylko wtedy, gdy data == null. Zwraca POPRZEDNIĄ wartość.
            object previous = Interlocked.CompareExchange(ref data, newValue, null);
            Console.WriteLine($"Exchanged: {previous is null && data == newValue}");

            previous = Interlocked.CompareExchange(ref data, new object(), null);
            Console.WriteLine($"Exchanged again: {previous is null}");
        }

        private void DoCounterExample()
        {
            int count = 0;
            long sum = 0;
            Parallel.For(0, 100_000, i =>
            {
                Interlocked.Increment(ref count);
                Interlocked.Add(ref sum, i);
            });
            Console.WriteLine($"Count = {count}, sum = {Interlocked.Read(ref sum)}");
        }

        private void DoExchangeExample()
        {
            // Prosta flaga "tylko pierwszy wykona pracę".
            int started = 0;
            int executions = 0;
            Parallel.For(0, 100, _ =>
            {
                if (Interlocked.Exchange(ref started, 1) == 0)
                {
                    executions++; // bezpieczne, bo wejdzie tu dokładnie jeden wątek
                }
            });
            Console.WriteLine($"Executions: {executions}");
        }

        private void DoCompareExchangeLoopExample()
        {
            // Dowolna operacja atomowa: policz nowy wynik i powtarzaj, jeśli ktoś w międzyczasie zmienił zmienną.
            int max = 0;
            Parallel.For(0, 1000, number =>
            {
                int current = Volatile.Read(ref max);
                while (number > current)
                {
                    int previous = Interlocked.CompareExchange(ref max, number, current);
                    if (previous == current)
                    {
                        break;
                    }
                    current = previous;
                }
            });
            Console.WriteLine($"Max: {max}");
        }
    }
}
