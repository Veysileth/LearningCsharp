using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Stos - LIFO (Last In, First Out). Push, Pop i Peek: O(1) (Push czasem O(n), gdy trzeba powiększyć tablicę).
     *  Zastosowania: cofanie operacji (undo), parsowanie, przechodzenie grafu w głąb (DFS).
     */
    public class LearningStacks : IDemo
    {
        public void Demo()
        {
            DoBasicExample();
            DoBracketsExample();
        }

        private void DoBasicExample()
        {
            Stack<string> stack = new();
            stack.Push("one");
            stack.Push("two");
            stack.Push("three");

            // Iteracja idzie od szczytu stosu i niczego nie zdejmuje.
            Console.WriteLine(string.Join(", ", stack));

            Console.WriteLine($"Peek: {stack.Peek()}, Count: {stack.Count}");
            Console.WriteLine($"Pop: {stack.Pop()}, Count: {stack.Count}");

            stack.Clear();

            // Pop i Peek na pustym stosie rzucają InvalidOperationException, TryPop zwraca false.
            Console.WriteLine($"TryPop on empty: {stack.TryPop(out _)}");
        }

        private void DoBracketsExample()
        {
            Console.WriteLine($"(a[b]): {AreBracketsBalanced("(a[b])")}");
            Console.WriteLine($"(a[b)]: {AreBracketsBalanced("(a[b)]")}");
        }

        private bool AreBracketsBalanced(string text)
        {
            Dictionary<char, char> pairs = new() { [')'] = '(', [']'] = '[', ['}'] = '{' };
            Stack<char> opened = new();

            foreach (char c in text)
            {
                if (pairs.ContainsValue(c))
                {
                    opened.Push(c);
                }
                else if (pairs.TryGetValue(c, out char expected) && (!opened.TryPop(out char last) || last != expected))
                {
                    return false;
                }
            }
            return opened.Count == 0;
        }
    }
}
