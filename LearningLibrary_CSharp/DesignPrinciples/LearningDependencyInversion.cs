using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.DesignPrinciples
{
    /*
     *  D w SOLID - Dependency Inversion Principle (zasada odwrócenia zależności)
     *
     *  Logika biznesowa nie powinna zależeć od szczegółów (baza, e-mail, pliki). Oba powinny zależeć od abstrakcji.
     *
     *  Trzy pojęcia, które łatwo pomylić:
     *  - Dependency Inversion - ZASADA: zależ od abstrakcji,
     *  - Dependency Injection - TECHNIKA: zależności dostajesz z zewnątrz (Patterns/Design/DependencyInjection),
     *  - Inversion of Control - OGÓLNA IDEA: to framework woła Twój kod (Patterns/InversionOfControl).
     */
    public class LearningDependencyInversion : IDemo
    {
        public void Demo()
        {
            new BadOrderService().PlaceOrder();

            new OrderService(new EmailSender()).PlaceOrder();
            new OrderService(new SmsSender()).PlaceOrder(); // zmiana szczegółu bez zmiany logiki
        }

        // ŹLE: logika jest na stałe związana z e-mailem i nie da się jej przetestować bez wysyłki.
        private class BadOrderService
        {
            private readonly EmailSender _sender = new();

            public void PlaceOrder() => _sender.Send("Order placed (bad)");
        }

        // Interfejs należy do logiki biznesowej - to ona określa, czego potrzebuje.
        private interface IMessageSender
        {
            void Send(string message);
        }

        private class EmailSender : IMessageSender
        {
            public void Send(string message) => Console.WriteLine($"Email: {message}");
        }

        private class SmsSender : IMessageSender
        {
            public void Send(string message) => Console.WriteLine($"Sms: {message}");
        }

        // DOBRZE
        private class OrderService
        {
            private readonly IMessageSender _sender;

            public OrderService(IMessageSender sender) => _sender = sender;

            public void PlaceOrder() => _sender.Send("Order placed");
        }
    }
}
