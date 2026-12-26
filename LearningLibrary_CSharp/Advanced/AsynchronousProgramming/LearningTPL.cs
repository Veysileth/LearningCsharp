using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming
{
    public class LearningTPL : IDemo
    {
        /*
         *  Task Parallel Library
         */

        public void Demo()
        {
            DoTaskExample();
            DoTaskWithReturnExample();
            DoTasksContinueWithExample();
            DoParallelExample();
            DoExceptionExample();
            DoCancellationExample();
            DoChildTasksExample();
        }

        private void DoParallelExample()
        {
            // Równoległość danych: ta sama operacja na wielu elementach. Wywołanie czeka na zakończenie całości.
            int[] squares = new int[5];
            Parallel.For(0, squares.Length, i => squares[i] = i * i); // każdy wątek pisze do innego indeksu
            Console.WriteLine($"Parallel.For: {string.Join(", ", squares)}");

            int sum = 0;
            ParallelOptions options = new() { MaxDegreeOfParallelism = 2 };
            Parallel.ForEach(squares, options, square => Interlocked.Add(ref sum, square));
            Console.WriteLine($"Parallel.ForEach: {sum}");

            // Równoległość zadań: różne operacje naraz.
            Parallel.Invoke(
                () => Console.WriteLine("Invoke 1"),
                () => Console.WriteLine("Invoke 2"));
        }

        private void DoExceptionExample()
        {
            Task task = Task.Run(() => throw new InvalidOperationException("Task failed"));
            try
            {
                task.Wait(); // Wait i Result opakowują wyjątek w AggregateException, await - nie
            }
            catch (AggregateException e)
            {
                // Handle rzuci ponownie wyjątki, dla których zwrócimy false.
                e.Handle(inner =>
                {
                    Console.WriteLine($"{inner.GetType().Name}: {inner.Message}, status: {task.Status}");
                    return inner is InvalidOperationException;
                });
            }
        }

        private void DoCancellationExample()
        {
            using CancellationTokenSource source = new();
            CancellationToken token = source.Token;

            Task task = Task.Run(() =>
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    Thread.Sleep(5);
                }
            }, token); // ten sam token sprawia, że status to Canceled, a nie Faulted

            source.CancelAfter(20);
            try
            {
                task.Wait();
            }
            catch (AggregateException e) when (e.InnerException is OperationCanceledException)
            {
                Console.WriteLine($"Status: {task.Status}");
            }
        }

        private void DoChildTasksExample()
        {
            // Zadanie nadrzędne czeka na dołączone podzadania. Task.Run na to nie pozwala, stąd StartNew.
            Task parent = Task.Factory.StartNew(() =>
            {
                Task.Factory.StartNew(() =>
                {
                    Thread.Sleep(20);
                    Console.WriteLine("Child finished");
                }, CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default);
            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);

            parent.Wait();
            Console.WriteLine("Parent finished");
        }

        private void DoTaskExample()
        {
            const int repetitions = 1000;

            Task task = Task.Run(() =>
            {
                for (int i = 0; i < repetitions; i++)
                {
                    Console.WriteLine("-");
                }
            });

            for (int i = 0; i < repetitions; i++)
            {
                Console.WriteLine("+");
            }

            task.Wait();
        }

        private void DoTaskWithReturnExample()
        {
            const int repetitions = 1000;

            Task<string> task = Task.Run<string>(() =>
            {
                for (int i = 0; i < repetitions; i++)
                {
                    Console.WriteLine("-");
                }
                return "returned";
            });

            for (int i = 0; i < repetitions; i++)
            {
                Console.WriteLine("+");
            }

            Console.WriteLine(task.Result); // Result czeka na zakończenie, więc Wait jest zbędne
        }

        private void DoTasksContinueWithExample()
        {
            Console.WriteLine("Start");

            Action actionA = () =>
            {
                Console.WriteLine("Continuing with actionA");
            };

            Action actionB = () =>
            {
                Console.WriteLine("Continuing with actionB");
            };

            Action actionC = () =>
            {
                Console.WriteLine("Continuing with actionC");
            };

            Task taskA = Task.Run(() => { Console.WriteLine("Starting taskA"); })
                .ContinueWith(cont => Console.WriteLine("Continuation"));

            // Kilka kontynuacji jednego zadania - ruszają po nim, w dowolnej kolejności względem siebie.
            Task.WaitAll(
                taskA.ContinueWith(_ => actionA()),
                taskA.ContinueWith(_ => actionB()),
                taskA.ContinueWith(_ => actionC()));

            // Kontynuacja warunkowa: tylko po błędzie. Gdy warunek nie zajdzie, dostaje status Canceled.
            Task.Run(() => throw new InvalidOperationException("Failed"))
                .ContinueWith(
                    failed => Console.WriteLine($"Handled: {failed.Exception.InnerException.Message}"),
                    TaskContinuationOptions.OnlyOnFaulted)
                .Wait();
        }
    }
}