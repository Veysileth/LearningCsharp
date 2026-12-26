using LearningCsharpLibrary.Advanced.AsynchronousProgramming.ThreadSynchronization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced.AsynchronousProgramming
{
    /*
     *  Synchronizacja jest potrzebna, gdy kilka wątków używa tych samych danych i przynajmniej jeden je zmienia.
     *
     *  Interlocked              - pojedyncza operacja na liczbie lub referencji, najszybsze
     *  lock (Monitor)           - krótka sekcja krytyczna, nie można w niej użyć await
     *  SemaphoreSlim            - najwyżej N wątków naraz, działa z await (WaitAsync)
     *  ManualResetEventSlim     - jeden wątek daje sygnał innym
     *  ThreadLocal/ThreadStatic - każdy wątek ma własną kopię, więc nie ma czego synchronizować
     *
     *  Zakleszczenie (deadlock): dwa wątki trzymają po jednej blokadzie i czekają na drugą.
     *  Zapobieganie: zawsze zakładać blokady w tej samej kolejności.
     *
     *  Przykłady poszczególnych mechanizmów są w folderze ThreadSynchronization.
     */
    public class LearningThreadSynchronization : IDemo
    {
        public void Demo()
        {
            DoSynchronizingWithThreadLocalExample();
            DoSynchronizingWithThreadStaticAttributeExample();
        }

        private void DoSynchronizingWithThreadLocalExample()
        {
            // Fabryka wartości początkowej uruchamia się w każdym wątku.
            new LearningThreadLocal().Demo();
        }

        private void DoSynchronizingWithThreadStaticAttributeExample()
        {
            // Inicjalizator pola działa tylko w pierwszym wątku. Pozostałe zaczynają od wartości domyślnej (0).
            new LearningThreadStaticAttribute().Demo();
        }
    }
}
