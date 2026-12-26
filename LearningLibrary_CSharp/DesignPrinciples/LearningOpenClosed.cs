using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.DesignPrinciples
{
    /*
     *  O w SOLID - Open/Closed Principle (zasada otwarte-zamknięte)
     *
     *  Kod powinien być otwarty na rozszerzenia, ale zamknięty na modyfikacje:
     *  nową funkcję dodajemy nową klasą, a nie zmianą istniejącej, już przetestowanej.
     *  Pomagają w tym wzorce Strategy, Decorator i Template Method.
     */
    public class LearningOpenClosed : IDemo
    {
        public void Demo()
        {
            Console.WriteLine($"Bad: {new BadDiscountCalculator().Calculate("vip", 100)}");

            DiscountCalculator calculator = new(new IDiscount[] { new VipDiscount(), new BigOrderDiscount() });
            Console.WriteLine($"Regular: {calculator.Calculate(new Order(100, false))}");
            Console.WriteLine($"Vip: {calculator.Calculate(new Order(100, true))}");
            Console.WriteLine($"Vip with big order: {calculator.Calculate(new Order(1000, true))}");
        }

        // ŹLE: każdy nowy rabat wymaga zmiany tej metody.
        private class BadDiscountCalculator
        {
            public decimal Calculate(string customerType, decimal price)
            {
                if (customerType == "vip") return price - 20;
                if (customerType == "student") return price - 10;
                return price;
            }
        }

        private record Order(decimal Price, bool IsVip);

        private interface IDiscount
        {
            decimal GetDiscount(Order order);
        }

        private class VipDiscount : IDiscount
        {
            public decimal GetDiscount(Order order) => order.IsVip ? 20 : 0;
        }

        private class BigOrderDiscount : IDiscount
        {
            public decimal GetDiscount(Order order) => order.Price >= 500 ? 50 : 0;
        }

        // DOBRZE: nowy rabat to nowa klasa, a ta zostaje bez zmian.
        private class DiscountCalculator
        {
            private readonly IEnumerable<IDiscount> _discounts;

            public DiscountCalculator(IEnumerable<IDiscount> discounts) => _discounts = discounts;

            public decimal Calculate(Order order) => order.Price - _discounts.Sum(discount => discount.GetDiscount(order));
        }
    }
}
