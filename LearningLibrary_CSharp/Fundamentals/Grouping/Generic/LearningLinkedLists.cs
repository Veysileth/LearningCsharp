using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Lista dwukierunkowa - każdy węzeł zna poprzednika (Previous) i następcę (Next).
     *  Wstawianie i usuwanie przy znanym węźle: O(1). Szukanie: O(n), brak dostępu po indeksie.
     *  W praktyce List<T> zwykle wygrywa, bo trzyma dane obok siebie w pamięci.
     */
    public class LearningLinkedLists : IDemo
    {
        public void Demo()
        {
            DoBasicExample();
            DoRemoveWhileIteratingExample();
        }

        private void DoBasicExample()
        {
            LinkedList<string> list = new();
            LinkedListNode<string> b = list.AddLast("b");
            list.AddFirst("a");
            list.AddLast("d");
            list.AddAfter(b, "c");
            Console.WriteLine(string.Join(" <-> ", list));

            Console.WriteLine($"Before b: {b.Previous.Value}, after b: {b.Next.Value}");
            Console.WriteLine($"Before first is null: {list.First.Previous is null}");

            list.Remove(b);             // O(1) - mamy węzeł
            list.Remove("d");           // O(n) - trzeba znaleźć wartość
            Console.WriteLine(string.Join(" <-> ", list));
        }

        private void DoRemoveWhileIteratingExample()
        {
            LinkedList<int> numbers = new(new[] { 1, 2, 3, 4, 5 });

            LinkedListNode<int> node = numbers.First;
            while (node != null)
            {
                LinkedListNode<int> next = node.Next; // po usunięciu node.Next będzie null
                if (node.Value % 2 == 0)
                {
                    numbers.Remove(node);
                }
                node = next;
            }
            Console.WriteLine($"Odd: {string.Join(", ", numbers)}");
        }
    }
}
