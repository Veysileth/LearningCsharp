using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Kolekcja do wzorca producent-konsument:
     *  - Take czeka, gdy kolekcja jest pusta,
     *  - Add czeka, gdy osiągnięto limit (boundedCapacity).
     *
     *  Domyślnie działa na ConcurrentQueue (FIFO), ale można podać np. ConcurrentStack.
     *  Blokuje wątek - w kodzie async lepszy jest System.Threading.Channels.
     */
    public class LearningBlockingCollections : IDemo
    {
        public void Demo()
        {
            DoProducerConsumerExample();
            DoTimeoutExample();
        }

        private void DoProducerConsumerExample()
        {
            using BlockingCollection<int> collection = new(boundedCapacity: 2);

            Task producer = Task.Run(() =>
            {
                try
                {
                    for (int i = 1; i <= 5; i++)
                    {
                        collection.Add(i); // czeka, jeśli konsument nie nadąża
                        Console.WriteLine($"Produced {i}");
                    }
                }
                finally
                {
                    // Bez tego konsument czekałby w nieskończoność.
                    collection.CompleteAdding();
                }
            });

            Task consumer = Task.Run(() =>
            {
                // Kończy się, gdy kolekcja jest pusta i wywołano CompleteAdding.
                foreach (int item in collection.GetConsumingEnumerable())
                {
                    Console.WriteLine($"Consumed {item}");
                    Thread.Sleep(10);
                }
            });

            Task.WaitAll(producer, consumer);
            Console.WriteLine($"IsCompleted: {collection.IsCompleted}");
        }

        private void DoTimeoutExample()
        {
            using BlockingCollection<int> collection = new();
            bool taken = collection.TryTake(out _, TimeSpan.FromMilliseconds(50));
            Console.WriteLine($"Taken from empty: {taken}");
        }
    }
}
