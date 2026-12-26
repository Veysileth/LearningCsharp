using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming
{
    /*
     *  Task-based Asynchronous Pattern
     *
     *  await nie blokuje wątku: metoda jest zawieszana, a wątek wraca do puli i może robić coś innego.
     *  Operacje I/O (sieć, dysk, baza) - await na metodzie ...Async. Ciężkie obliczenia - Task.Run.
     *
     *  Zasady:
     *  - async "do samego końca" - .Result i .Wait() mogą spowodować zakleszczenie (deadlock) w UI i starym ASP.NET,
     *  - async void tylko w obsłudze zdarzeń, bo wyjątku nie da się złapać na zewnątrz,
     *  - w bibliotekach ConfigureAwait(false), gdy nie trzeba wracać do pierwotnego kontekstu.
     */
    public class LearningTAP : IDemo
    {
        public void Demo()
        {
            // IDemo.Demo jest synchroniczne, więc tutaj musimy zablokować wątek. Normalnie: await DemoAsync();
            DemoAsync().GetAwaiter().GetResult();
        }

        public async Task DemoAsync()
        {
            await DoAsyncAwaitExample();
            await DoWhenAllExample();
            await DoWhenAnyExample();
            await DoExceptionExample();
            await DoCancellationExample();
            await DoProgressExample();
            await DoValueTaskExample();
            await DoAsyncStreamExample();
            await DoTaskCompletionSourceExample();
        }

        private async Task DoAsyncAwaitExample()
        {
            Task<int> task = GetNumberAsync(1);    // operacja już wystartowała
            Console.WriteLine("Doing something else");
            int number = await task;               // await rozpakowuje wynik z Task<int>
            Console.WriteLine($"Number: {number}");
        }

        private async Task<int> GetNumberAsync(int number, int delay = 20)
        {
            await Task.Delay(delay); // udaje np. zapytanie HTTP. Thread.Sleep zablokowałby wątek.
            return number;
        }

        private async Task DoWhenAllExample()
        {
            // await jeden po drugim trwałby 3 x dłużej. WhenAll czeka na wszystkie naraz.
            int[] results = await Task.WhenAll(GetNumberAsync(1), GetNumberAsync(2), GetNumberAsync(3));
            Console.WriteLine($"WhenAll: {string.Join(", ", results)}"); // kolejność jak na wejściu
        }

        private async Task DoWhenAnyExample()
        {
            // Pierwsza zakończona wygrywa, pozostałe działają dalej.
            Task<int> first = await Task.WhenAny(GetNumberAsync(1, delay: 2000), GetNumberAsync(2, delay: 10));
            Console.WriteLine($"WhenAny: {await first}");
        }

        private async Task DoExceptionExample()
        {
            try
            {
                await FailAsync("single");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"Caught: {e.Message}"); // await rzuca oryginalny wyjątek
            }

            Task all = Task.WhenAll(FailAsync("first"), FailAsync("second"));
            try
            {
                await all; // rzuci tylko jeden z wyjątków...
            }
            catch (InvalidOperationException e)
            {
                // ...a komplet jest w Task.Exception.
                Console.WriteLine($"Caught: {e.Message}, all: {all.Exception.InnerExceptions.Count}");
            }
        }

        private async Task FailAsync(string message)
        {
            await Task.Yield();
            throw new InvalidOperationException(message);
        }

        private async Task DoCancellationExample()
        {
            // Anulowanie jest kooperacyjne: metoda musi sama sprawdzać token lub przekazywać go dalej.
            using CancellationTokenSource source = new(TimeSpan.FromMilliseconds(50));
            try
            {
                await LongOperationAsync(source.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Canceled");
            }
        }

        private async Task LongOperationAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(10, cancellationToken);
            }
        }

        private async Task DoProgressExample()
        {
            await DownloadAsync(new ConsoleProgress());
        }

        private async Task DownloadAsync(IProgress<int> progress)
        {
            for (int percent = 0; percent <= 100; percent += 50)
            {
                await Task.Delay(1);
                progress?.Report(percent);
            }
        }

        // W aplikacji z UI użyj gotowej klasy Progress<T> - sama wraca do wątku interfejsu.
        private class ConsoleProgress : IProgress<int>
        {
            public void Report(int value) => Console.WriteLine($"Progress: {value}%");
        }

        private int? _cached;

        private async Task DoValueTaskExample()
        {
            Console.WriteLine($"ValueTask: {await GetCachedAsync()}, {await GetCachedAsync()}");
        }

        // ValueTask unika alokacji, gdy wynik często jest dostępny od razu. Wolno na nim zrobić await tylko raz.
        private ValueTask<int> GetCachedAsync()
        {
            return _cached.HasValue ? new ValueTask<int>(_cached.Value) : new ValueTask<int>(LoadAsync());

            async Task<int> LoadAsync()
            {
                _cached = await GetNumberAsync(5);
                return _cached.Value;
            }
        }

        private async Task DoAsyncStreamExample()
        {
            // Strumień asynchroniczny (C# 8) - elementy przychodzą stopniowo, np. strony z API.
            await foreach (int number in GetNumbersAsync())
            {
                Console.WriteLine($"Stream: {number}");
            }
        }

        private async IAsyncEnumerable<int> GetNumbersAsync()
        {
            for (int i = 1; i <= 3; i++)
            {
                yield return await GetNumberAsync(i, delay: 5);
            }
        }

        private async Task DoTaskCompletionSourceExample()
        {
            // TaskCompletionSource zamienia stare API oparte na callbackach w Task.
            TaskCompletionSource<string> source = new(TaskCreationOptions.RunContinuationsAsynchronously);
            ThreadPool.QueueUserWorkItem(_ => source.SetResult("callback finished"));
            Console.WriteLine(await source.Task);
        }
    }
}
