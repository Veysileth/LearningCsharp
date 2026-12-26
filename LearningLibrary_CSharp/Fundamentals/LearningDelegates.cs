using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Delegat to typ opisujący sygnaturę metody - pozwala przekazywać metody jak zwykłe wartości.
     *  Action - nic nie zwraca. Func - ostatni typ to typ zwracany. Predicate<T> - zwraca bool.
     */
    public class LearningDelegates : IDemo
    {
        public delegate void Delegate();

        public delegate bool BoolDelegate();

        public delegate bool BoolDelegateWithArg(int i);

        private Delegate _delegateFunction;
        private BoolDelegate _boolDelegateFunction;
        private BoolDelegateWithArg _boolDelegateWithArgFunction;

        private Action _action;
        private Action<int, float> _actionIntFloat;

        private Func<bool> _boolFunction;
        private Func<int, float, bool> _boolFunctionIntFloat;

        public void Demo()
        {
            _delegateFunction = MyFirstDelegateFunction;
            _delegateFunction();

            _delegateFunction += MySecondDelegateFunction;
            _delegateFunction();

            _delegateFunction += delegate () { Console.WriteLine("test1"); };
            _delegateFunction();

            _delegateFunction += () => { Console.WriteLine("test2"); };
            _delegateFunction();

            _action = () => Console.WriteLine("First subscriber");
            _action += () => throw new InvalidOperationException("Second subscriber failed");
            _action += () => Console.WriteLine("Third subscriber");

            //Bezpieczne z uwagi na wielowątkowość
            var action = _action;

            //W normalnej sytuacji zwrócenie wyjątku przerywa wykonywanie funkcji pozostałych subskrybentów.
            foreach (Action handler in action.GetInvocationList())
            {
                try
                {
                    handler();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            _boolDelegateFunction = MyFirstBoolDelegateFunction;
            _ = _boolDelegateFunction();

            _boolDelegateFunction = MySecondBoolDelegateFunction;
            _ = _boolDelegateFunction();

            _boolDelegateWithArgFunction = MyFirstBoolDelegateWithArgFunction;
            _ = _boolDelegateWithArgFunction(1);

            _boolDelegateWithArgFunction = MySecondBoolDelegateWithArgFunction;
            _ = _boolDelegateWithArgFunction(2);

            DoActionAndFuncExample();
            DoMulticastResultExample();
            DoUnsubscribeExample();
            DoDelegateAsParameterExample();
        }

        private void DoActionAndFuncExample()
        {
            // Gotowe typy zwykle wystarczają zamiast własnych delegatów.
            _actionIntFloat = (i, f) => Console.WriteLine($"Action: {i}, {f}");
            _actionIntFloat(1, 2);

            _boolFunction = () => true;
            _boolFunctionIntFloat = (i, f) => i > f;
            Console.WriteLine($"Func: {_boolFunction()}, {_boolFunctionIntFloat(1, 2)}");
        }

        private void DoMulticastResultExample()
        {
            // Zwykłe wywołanie zwraca tylko wynik OSTATNIEJ metody z listy.
            Func<int> numbers = () => 1;
            numbers += () => 2;
            Console.WriteLine($"Last result: {numbers()}");

            IEnumerable<int> all = numbers.GetInvocationList().Cast<Func<int>>().Select(function => function());
            Console.WriteLine($"All results: {string.Join(", ", all)}");
        }

        private void DoUnsubscribeExample()
        {
            Action first = () => Console.WriteLine("first");
            Action second = () => Console.WriteLine("second");

            // Delegaty są niemodyfikowalne: += i -= tworzą nowy obiekt.
            // Lambdy nie da się odpiąć, wpisując ją drugi raz - trzeba ją zapamiętać w zmiennej.
            Action both = first + second;
            both -= first;
            both();

            both -= second;
            Console.WriteLine($"Empty delegate is null: {both is null}");
            both?.Invoke(); // dlatego wywołujemy przez ?.
        }

        private void DoDelegateAsParameterExample()
        {
            int[] numbers = { 1, 2, 3, 4 };
            Console.WriteLine($"Even: {string.Join(", ", Filter(numbers, number => number % 2 == 0))}");
            Console.WriteLine($"Big: {string.Join(", ", Filter(numbers, IsBig))}"); // grupa metod
        }

        private List<int> Filter(int[] numbers, Predicate<int> predicate)
        {
            List<int> result = new();
            foreach (int number in numbers)
            {
                if (predicate(number))
                {
                    result.Add(number);
                }
            }
            return result;
        }

        private bool IsBig(int number) => number > 2;

        private void MyFirstDelegateFunction()
        {
        }

        private void MySecondDelegateFunction()
        {
        }

        private bool MyFirstBoolDelegateFunction()
        {
            return true;
        }

        private bool MySecondBoolDelegateFunction()
        {
            return true;
        }

        private bool MyFirstBoolDelegateWithArgFunction(int i)
        {
            return true;
        }

        private bool MySecondBoolDelegateWithArgFunction(int i)
        {
            return true;
        }
    }
}