using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Patterns.InversionOfControl
{
    /*
     *  Inversion of Control (odwrócenie sterowania) - "nie dzwoń do nas, my zadzwonimy do Ciebie".
     *  To nie Twój kod steruje przebiegiem, tylko framework wywołuje Twój kod.
     *  Przykłady: zdarzenia, Template Method, kontroler ASP.NET, kontener DI.
     *
     *  Kontener IoC sam tworzy obiekty wraz z zależnościami i pilnuje czasu ich życia:
     *  - Transient - nowy obiekt przy każdym pobraniu,
     *  - Scoped    - jeden obiekt na zakres (w ASP.NET: na żądanie HTTP),
     *  - Singleton - jeden obiekt na cały program.
     *
     *  Poniżej jest uproszczony kontener, żeby pokazać, jak to działa.
     *  W prawdziwym projekcie użyj pakietu Microsoft.Extensions.DependencyInjection.
     */
    public class LearningInversionOfControl : IDemo
    {
        public void Demo()
        {
            DoCallbackExample();
            DoContainerExample();
            DoLifetimeExample();
            DoMissingRegistrationExample();
        }

        private void DoCallbackExample()
        {
            // Metoda Run steruje przebiegiem, my dostarczamy tylko krok w środku.
            Run(() => Console.WriteLine("My code"));
        }

        private void Run(Action step)
        {
            Console.WriteLine("Framework: start");
            step();
            Console.WriteLine("Framework: stop");
        }

        private void DoContainerExample()
        {
            Container container = new();
            container.AddTransient<IMessageSender, EmailSender>();
            container.AddTransient<OrderService, OrderService>();

            // Kontener sam zauważył, że OrderService potrzebuje IMessageSender.
            container.Get<OrderService>().PlaceOrder();
        }

        private void DoLifetimeExample()
        {
            Container container = new();
            container.AddTransient<EmailSender, EmailSender>();
            container.AddSingleton<IMessageSender, EmailSender>();

            Console.WriteLine($"Transient same: {ReferenceEquals(container.Get<EmailSender>(), container.Get<EmailSender>())}");
            Console.WriteLine($"Singleton same: {ReferenceEquals(container.Get<IMessageSender>(), container.Get<IMessageSender>())}");

            // Pułapka (captive dependency): Singleton trzymający obiekt Scoped lub Transient wydłuża mu życie.
        }

        private void DoMissingRegistrationExample()
        {
            try
            {
                new Container().Get<IMessageSender>();
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private class Container
        {
            private readonly Dictionary<Type, Func<object>> _factories = new();

            public void AddTransient<TService, TImplementation>() where TImplementation : TService
            {
                _factories[typeof(TService)] = () => Create(typeof(TImplementation));
            }

            public void AddSingleton<TService, TImplementation>() where TImplementation : TService
            {
                Lazy<object> instance = new(() => Create(typeof(TImplementation)));
                _factories[typeof(TService)] = () => instance.Value;
            }

            public T Get<T>() => (T)Get(typeof(T));

            private object Get(Type type)
            {
                return _factories.TryGetValue(type, out Func<object> factory)
                    ? factory()
                    : throw new InvalidOperationException($"{type.Name} is not registered");
            }

            private object Create(Type type)
            {
                // Refleksja: bierzemy konstruktor i rekurencyjnie pobieramy jego parametry.
                var constructor = type.GetConstructors().Single();
                object[] arguments = constructor.GetParameters().Select(parameter => Get(parameter.ParameterType)).ToArray();
                return constructor.Invoke(arguments);
            }
        }

        private interface IMessageSender
        {
            void Send(string message);
        }

        private class EmailSender : IMessageSender
        {
            public void Send(string message) => Console.WriteLine($"Email: {message}");
        }

        private class OrderService
        {
            private readonly IMessageSender _sender;

            public OrderService(IMessageSender sender) => _sender = sender;

            public void PlaceOrder() => _sender.Send("Order placed");
        }
    }
}
