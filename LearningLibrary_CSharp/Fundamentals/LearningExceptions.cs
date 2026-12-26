using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Wyjątek sygnalizuje sytuację, której metoda nie umie obsłużyć.
     *  - łap tylko te wyjątki, z którymi potrafisz coś zrobić, i nigdy nie zostawiaj pustego catch,
     *  - nie używaj wyjątków do zwykłego sterowania programem - są wolne (int.TryParse zamiast int.Parse w try).
     */
    public class LearningExceptions : IDemo
    {
        public void Demo()
        {
            DoTryCatchFinallyExample();
            DoCatchOrderExample();
            DoFilterExample();
            DoCustomExceptionExample();
            DoRethrowExample();
            DoTryPatternExample();
        }

        private void DoTryCatchFinallyExample()
        {
            try
            {
                _ = int.Parse("text");
                Console.WriteLine("Never printed");
            }
            catch (FormatException e)
            {
                Console.WriteLine($"catch: {e.GetType().Name}");
            }
            finally
            {
                Console.WriteLine("finally"); // wykona się z wyjątkiem i bez niego, także po return
            }
        }

        private void DoCatchOrderExample()
        {
            try
            {
                string text = null;
                ArgumentCheck(text);
            }
            catch (ArgumentNullException e)     // od najbardziej szczegółowego...
            {
                Console.WriteLine($"Null argument: {e.ParamName}");
            }
            catch (ArgumentException)           // ...do ogólnego. Odwrotna kolejność się nie skompiluje.
            {
                Console.WriteLine("Other argument error");
            }
        }

        private void ArgumentCheck(string text)
        {
            if (text is null) throw new ArgumentNullException(nameof(text));
            if (text.Length == 0) throw new ArgumentException("Text is empty", nameof(text));
        }

        private void DoFilterExample()
        {
            foreach (int code in new[] { 404, 500 })
            {
                try
                {
                    throw new HttpStatusException(code);
                }
                catch (HttpStatusException e) when (e.StatusCode == 404) // filtr wybiera, które wyjątki łapać
                {
                    Console.WriteLine("Not found");
                }
                catch (HttpStatusException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        private void DoCustomExceptionExample()
        {
            try
            {
                LoadConfiguration();
            }
            catch (ConfigurationException e)
            {
                // InnerException zachowuje pierwotną przyczynę.
                Console.WriteLine($"{e.Message}, reason: {e.InnerException.GetType().Name}");
            }
        }

        private void LoadConfiguration()
        {
            try
            {
                _ = int.Parse("not a number");
            }
            catch (FormatException e)
            {
                throw new ConfigurationException("Invalid configuration", e);
            }
        }

        private void DoRethrowExample()
        {
            Console.WriteLine($"throw; keeps original place: {GetStackTrace(RethrowCorrectly).Contains(nameof(Fail))}");
            Console.WriteLine($"throw e; keeps original place: {GetStackTrace(RethrowIncorrectly).Contains(nameof(Fail))}");
        }

        private string GetStackTrace(Action action)
        {
            try
            {
                action();
                return "";
            }
            catch (InvalidOperationException e)
            {
                return e.StackTrace;
            }
        }

        // Bez inliningu, żeby metoda na pewno była widoczna w śladzie stosu.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private void Fail() => throw new InvalidOperationException();

        private void RethrowCorrectly()
        {
            try { Fail(); }
            catch (InvalidOperationException) { throw; }
        }

        private void RethrowIncorrectly()
        {
            try { Fail(); }
    #pragma warning disable CA2200 // celowy błąd: ślad stosu zaczyna się od nowa
            catch (InvalidOperationException e) { throw e; }
    #pragma warning restore CA2200
        }

        private void DoTryPatternExample()
        {
            // Błędne dane od użytkownika to nic wyjątkowego.
            Console.WriteLine($"Parsed: {int.TryParse("12a", out int number)}, value: {number}");
        }

        // Nazwa kończy się na Exception, a konstruktor przyjmuje też wyjątek wewnętrzny.
        private class ConfigurationException : Exception
        {
            public ConfigurationException(string message, Exception innerException) : base(message, innerException)
            {
            }
        }

        private class HttpStatusException : Exception
        {
            public HttpStatusException(int statusCode) : base($"Status code: {statusCode}") => StatusCode = statusCode;

            public int StatusCode { get; }
        }
    }
}
