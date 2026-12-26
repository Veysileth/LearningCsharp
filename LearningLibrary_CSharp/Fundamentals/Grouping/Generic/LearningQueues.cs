using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Kolejka - FIFO (First In, First Out). Enqueue, Dequeue i Peek: O(1).
     *  Zastosowania: zadania do przetworzenia, przechodzenie grafu wszerz (BFS).
     */
    public class LearningQueues : IDemo
    {
        private readonly Queue<string> numbers = new();

        public void Demo()
        {
            numbers.Enqueue("one");
            numbers.Enqueue("two");
            numbers.Enqueue("three");
            numbers.Enqueue("four");
            numbers.Enqueue("five");

            foreach (string number in numbers)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine($"Dequeuing '{numbers.Dequeue()}'");
            Console.WriteLine($"Peek at next item to dequeue: {numbers.Peek()}");
            Console.WriteLine($"Dequeuing '{numbers.Dequeue()}'");

            Queue<string> queueCopy = new(numbers.ToArray());

            Console.WriteLine("Contents of the first copy:");
            foreach (string number in queueCopy)
            {
                Console.WriteLine(number);
            }

            // Dequeue i Peek na pustej kolejce rzucają InvalidOperationException, TryDequeue zwraca false.
            while (queueCopy.TryDequeue(out string number))
            {
                Console.WriteLine($"Processed '{number}'");
            }
            Console.WriteLine($"Copy: {queueCopy.Count}, original: {numbers.Count}, contains 'five': {numbers.Contains("five")}");
        }
    }
}