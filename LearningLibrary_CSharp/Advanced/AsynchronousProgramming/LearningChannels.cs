using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming
{
    /*
     *  Channel - kolejka producent-konsument dla kodu asynchronicznego.
     *  Działa podobnie do BlockingCollection, ale czekanie przez await nie blokuje wątku.
     *
     *  Bounded   - ograniczona pojemność, szybki producent czeka na konsumenta (backpressure)
     *  Unbounded - bez limitu, przy zbyt wolnym konsumencie może zabraknąć pamięci
     */
    public class LearningChannels : IDemo
    {
        public void Demo()
        {
            DemoAsync().GetAwaiter().GetResult();
        }

        public async Task DemoAsync()
        {
            await DoProducerConsumerExample();
            await DoMultipleConsumersExample();
            await DoFullModeExample();
            await DoErrorExample();
        }

        private async Task DoProducerConsumerExample()
        {
            Channel<int> channel = Channel.CreateBounded<int>(capacity: 2);

            Task producer = ProduceAsync(channel.Writer, 5);
            List<int> received = new();
            await foreach (int item in channel.Reader.ReadAllAsync()) // kończy się po Complete i opróżnieniu kanału
            {
                received.Add(item);
            }
            await producer;
            Console.WriteLine($"Received: {string.Join(", ", received)}");
        }

        // Metoda dostaje tylko Writer, więc nie może przypadkiem czytać.
        private async Task ProduceAsync(ChannelWriter<int> writer, int count)
        {
            try
            {
                for (int i = 1; i <= count; i++)
                {
                    await writer.WriteAsync(i); // czeka, gdy kanał jest pełny
                }
            }
            finally
            {
                writer.Complete(); // bez tego konsument czekałby w nieskończoność
            }
        }

        private async Task DoMultipleConsumersExample()
        {
            Channel<int> channel = Channel.CreateUnbounded<int>();
            int sum = 0;

            // Każdy element trafia do dokładnie jednego konsumenta.
            Task[] consumers = Enumerable.Range(0, 3).Select(_ => Task.Run(async () =>
            {
                await foreach (int item in channel.Reader.ReadAllAsync())
                {
                    Interlocked.Add(ref sum, item);
                }
            })).ToArray();

            await ProduceAsync(channel.Writer, 100);
            await Task.WhenAll(consumers);
            Console.WriteLine($"Sum: {sum}");
        }

        private async Task DoFullModeExample()
        {
            // Zamiast czekać, można odrzucać najstarsze elementy - np. gdy liczy się tylko najnowszy odczyt.
            Channel<int> channel = Channel.CreateBounded<int>(new BoundedChannelOptions(2)
            {
                FullMode = BoundedChannelFullMode.DropOldest
            });
            await ProduceAsync(channel.Writer, 5);

            List<int> left = new();
            while (channel.Reader.TryRead(out int item))
            {
                left.Add(item);
            }
            Console.WriteLine($"Left: {string.Join(", ", left)}");
        }

        private async Task DoErrorExample()
        {
            // Complete z wyjątkiem przekazuje błąd producenta do konsumenta.
            Channel<int> channel = Channel.CreateUnbounded<int>();
            channel.Writer.Complete(new InvalidOperationException("Producer failed"));
            try
            {
                await foreach (int _ in channel.Reader.ReadAllAsync())
                {
                }
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
