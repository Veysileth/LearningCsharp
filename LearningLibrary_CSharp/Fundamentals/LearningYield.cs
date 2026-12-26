using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  yield return tworzy iterator: kompilator generuje maszynę stanów implementującą IEnumerator.
     *  Elementy powstają dopiero wtedy, gdy ktoś o nie poprosi (lazy evaluation).
     */
    public class LearningYield : IDemo
    {
        public void Demo()
        {
            DoLazyExample();
            DoInfiniteExample();
            DoYieldBreakExample();
            DoMultipleEnumerationExample();
            DoArgumentValidationExample();
            DoCustomCollectionExample();
        }

        private void DoLazyExample()
        {
            IEnumerable<int> numbers = GetNumbers(); // jeszcze nic się nie wykonało
            Console.WriteLine("Before foreach");
            foreach (int number in numbers)
            {
                Console.WriteLine($"Received {number}");
                if (number == 2)
                {
                    break; // reszta metody się nie wykona, ale finally tak
                }
            }
        }

        private IEnumerable<int> GetNumbers()
        {
            try
            {
                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"Producing {i}");
                    yield return i;
                }
            }
            finally
            {
                Console.WriteLine("Iterator disposed");
            }
        }

        private void DoInfiniteExample()
        {
            // Nieskończona sekwencja jest bezpieczna, dopóki ją ograniczymy.
            Console.WriteLine($"Fibonacci: {string.Join(", ", Fibonacci().Take(8))}");
        }

        private IEnumerable<int> Fibonacci()
        {
            (int current, int next) = (0, 1);
            while (true)
            {
                yield return current;
                (current, next) = (next, current + next);
            }
        }

        private void DoYieldBreakExample()
        {
            int[] numbers = { 1, 2, -1, 3 };
            Console.WriteLine($"Until negative: {string.Join(", ", TakeUntilNegative(numbers))}");
        }

        private IEnumerable<int> TakeUntilNegative(IEnumerable<int> numbers)
        {
            foreach (int number in numbers)
            {
                if (number < 0)
                {
                    yield break; // kończy sekwencję
                }
                yield return number;
            }
        }

        private void DoMultipleEnumerationExample()
        {
            int executions = 0;
            IEnumerable<int> Numbers()
            {
                executions++;
                yield return 1;
            }

            IEnumerable<int> numbers = Numbers();
            _ = numbers.Count();
            _ = numbers.Sum();
            Console.WriteLine($"Executions: {executions}"); // każde przejście uruchamia metodę od nowa

            List<int> materialized = numbers.ToList(); // ToList wykonuje iterator raz i zapamiętuje wynik
            _ = materialized.Count;
            _ = materialized.Sum();
            Console.WriteLine($"Executions after ToList: {executions}");
        }

        private void DoArgumentValidationExample()
        {
            // Wyjątek z metody z yield poleci dopiero przy iteracji...
            IEnumerable<int> late = RepeatLate(-1);
            Console.WriteLine("No exception yet");
            try
            {
                _ = late.ToList();
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Exception while iterating");
            }

            // ...dlatego walidację wydziela się do zwykłej metody, a yield do funkcji lokalnej.
            try
            {
                _ = RepeatEager(-1);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Exception while calling");
            }
        }

        private IEnumerable<int> RepeatLate(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            for (int i = 0; i < count; i++) yield return i;
        }

        private IEnumerable<int> RepeatEager(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            return Iterate();

            IEnumerable<int> Iterate()
            {
                for (int i = 0; i < count; i++) yield return i;
            }
        }

        private void DoCustomCollectionExample()
        {
            foreach (string day in new Weekend())
            {
                Console.WriteLine(day);
            }
        }

        // yield to najprostszy sposób na zaimplementowanie IEnumerable<T> (porównaj ze wzorcem Iterator).
        private class Weekend : IEnumerable<string>
        {
            public IEnumerator<string> GetEnumerator()
            {
                yield return "Saturday";
                yield return "Sunday";
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}
