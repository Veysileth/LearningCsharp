using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Nieuporządkowany zbiór bezpieczny wątkowo, dopuszcza duplikaty.
     *  Każdy wątek ma własną listę lokalną, więc jest najszybszy, gdy TEN SAM wątek dodaje i pobiera.
     *  W układzie producent-konsument lepszy będzie ConcurrentQueue.
     */
    public class LearningConcurrentBags : IDemo
    {
        public void Demo()
        {
            ConcurrentBag<int> bag = new();

            // Ze zwykłą List<int> część elementów mogłaby zniknąć albo poleciałby wyjątek.
            Parallel.For(0, 1000, i => bag.Add(i));
            Console.WriteLine($"Count: {bag.Count}, sum: {bag.Sum()}");

            // Nie wiadomo, który element dostaniemy.
            if (bag.TryTake(out _))
            {
                Console.WriteLine($"Count after TryTake: {bag.Count}");
            }
        }
    }
}
