using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Patterns.Design.DependencyInjection
{
    /*
     *  Wstrzykiwanie zależności: klasa nie tworzy swoich zależności przez new, tylko dostaje je z zewnątrz.
     *  Zyski: łatwe testy (podstawiamy atrapę), wymienne implementacje, zależności widoczne w konstruktorze.
     */
    public class LearningDependencyInjection : IDemo, IDesignPattern
    {
        public static LevelScale UsageFrequency { get; } = LevelScale.High;
        public static LevelScale Hardness { get; } = LevelScale.MediumLow;

        public void Demo()
        {
            DoConstructorInjectionExample();
            DoPropertyInjectionExample();
            DoMethodInjectionExample();
        }

        private void DoConstructorInjectionExample()
        {
            // Najlepszy domyślny wybór: obiekt od początku ma wszystko, czego potrzebuje.
            // Miejsce, w którym składa się cały program (np. Main), to Composition Root.
            IClock clock = new FixedClock(new DateTime(2024, 1, 1, 8, 0, 0));
            GreetingService service = new(clock);
            Console.WriteLine(service.Greet());

            try
            {
                _ = new GreetingService(null);
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine($"Missing dependency: {e.ParamName}");
            }
        }

        private void DoPropertyInjectionExample()
        {
            // Dla zależności opcjonalnych, które mają sensowną wartość domyślną.
            ReportService service = new();
            service.Create();
            service.Logger = new ConsoleLogger();
            service.Create();
        }

        private void DoMethodInjectionExample()
        {
            // Gdy zależność jest potrzebna w jednej metodzie albo zmienia się przy każdym wywołaniu.
            IClock evening = new FixedClock(new DateTime(2024, 1, 1, 20, 0, 0));
            Console.WriteLine($"Is evening: {IsEvening(evening)}");
        }

        private bool IsEvening(IClock clock) => clock.Now.Hour >= 18;

        private interface IClock
        {
            DateTime Now { get; }
        }

        // Używana w prawdziwym programie.
        private class SystemClock : IClock
        {
            public DateTime Now => DateTime.Now;
        }

        // Używana w testach - wynik nie zależy od tego, o której godzinie je uruchomimy.
        private class FixedClock : IClock
        {
            public FixedClock(DateTime now) => Now = now;

            public DateTime Now { get; }
        }

        private class GreetingService
        {
            private readonly IClock _clock;

            public GreetingService(IClock clock)
            {
                _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            }

            public string Greet() => _clock.Now.Hour < 18 ? "Good morning" : "Good evening";
        }

        private interface ILogger
        {
            void Log(string message);
        }

        private class ConsoleLogger : ILogger
        {
            public void Log(string message) => Console.WriteLine($"Log: {message}");
        }

        // Wzorzec Null Object - "pusta" implementacja zamiast sprawdzania null.
        private class NullLogger : ILogger
        {
            public void Log(string message)
            {
            }
        }

        private class ReportService
        {
            public ILogger Logger { get; set; } = new NullLogger();

            public void Create() => Logger.Log("Report created");
        }
    }
}
