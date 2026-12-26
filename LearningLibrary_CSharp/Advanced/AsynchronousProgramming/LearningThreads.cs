using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming
{
    public class LearningThreads : IDemo
    {
        private const int repetitions = 1000;

        public void Demo()
        {
            DoExampleThread();
            DoExampleThreadPool();
            DoExampleBackgroundThread();
        }

        private void DoExampleThread()
        {
            ThreadStart threadStart = () => DoWork("+");
            Thread thread = new Thread(threadStart);
            thread.Priority = ThreadPriority.Lowest; // przed startem - wątek mógłby się już zakończyć
            thread.Start();

            for (int i = 0; i < repetitions; i++)
            {
                Console.WriteLine("-");
            }

            thread.Join();
            Console.WriteLine($"+ thread state: {thread.ThreadState}");
        }

        private void DoExampleThreadPool()
        {
            /*
             *  ThreadPool > Thread on fast ms/s methods.
             */
            ThreadPool.QueueUserWorkItem(DoWork, "+");

            for (int i = 0; i < repetitions; i++)
            {
                Console.WriteLine("-");
            }

            /*
             *  Retarded. Never do that on prod.
             */
            Thread.Sleep(1000);
        }

        private void DoExampleBackgroundThread()
        {
            /*
             *  Wątek pierwszoplanowy (domyślny) nie pozwala zakończyć programu, dopóki działa.
             *  Wątek w tle jest przerywany razem z programem. Wątki z ThreadPool zawsze działają w tle.
             */
            Thread thread = new Thread(() =>
            {
                Console.WriteLine($"Background: {Thread.CurrentThread.IsBackground}, pool: {Thread.CurrentThread.IsThreadPoolThread}");
            });
            thread.IsBackground = true;
            thread.Name = "My background thread"; // ułatwia debugowanie
            thread.Start();

            bool finished = thread.Join(TimeSpan.FromSeconds(5)); // czekanie z limitem czasu
            Console.WriteLine($"Finished: {finished}");
        }

        private void DoWork(object state)
        {
            for (int i = 0; i < repetitions; i++)
            {
                Console.WriteLine(state);
            }
        }
    }
}