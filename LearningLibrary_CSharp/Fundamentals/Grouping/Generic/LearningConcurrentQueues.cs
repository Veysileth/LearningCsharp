using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Kolejka FIFO bezpieczna wątkowo. Nie ma Dequeue ani Peek - tylko wersje Try...,
     *  bo między sprawdzeniem Count a pobraniem inny wątek mógłby opróżnić kolejkę.
     */
    public class LearningConcurrentQueues : IDemo
    {
        public void Demo()
        {
            ConcurrentQueue<int> queue = new();
            for (int i = 1; i <= 1000; i++)
            {
                queue.Enqueue(i);
            }

            if (queue.TryPeek(out int first))
            {
                Console.WriteLine($"First: {first}");
            }

            // Kilku konsumentów - każdy element trafi dokładnie do jednego z nich.
            int sum = 0;
            Action consume = () =>
            {
                while (queue.TryDequeue(out int number))
                {
                    System.Threading.Interlocked.Add(ref sum, number);
                }
            };
            Parallel.Invoke(consume, consume, consume);

            // IsEmpty jest lepsze niż Count == 0.
            Console.WriteLine($"Sum: {sum}, empty: {queue.IsEmpty}");
        }
    }
}
