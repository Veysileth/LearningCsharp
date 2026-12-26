using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Stos LIFO bezpieczny wątkowo. Dodatkowo potrafi atomowo dodać lub zdjąć kilka elementów naraz.
     */
    public class LearningConcurrentStacks : IDemo
    {
        public void Demo()
        {
            ConcurrentStack<int> stack = new();
            stack.Push(1);
            stack.PushRange(new[] { 2, 3, 4 }); // inny wątek nie wejdzie pomiędzy te elementy

            if (stack.TryPeek(out int top))
            {
                Console.WriteLine($"Top: {top}");
            }

            int[] buffer = new int[2];
            int popped = stack.TryPopRange(buffer); // zwraca liczbę faktycznie zdjętych elementów
            Console.WriteLine($"Popped {popped}: {string.Join(", ", buffer)}");

            Parallel.For(0, 1000, i => stack.Push(i));
            Console.WriteLine($"Count: {stack.Count}");

            stack.Clear();
            Console.WriteLine($"TryPop on empty: {stack.TryPop(out _)}");
        }
    }
}
