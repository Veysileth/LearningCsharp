using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.DesignPrinciples
{
    /*
     *  S w SOLID - Single Responsibility Principle (zasada jednej odpowiedzialności)
     *
     *  Klasa powinna mieć tylko jeden powód do zmiany.
     *  Sygnały ostrzegawcze: nazwa typu "Manager" lub "Helper", słowo "i" w opisie klasy, bardzo wiele zależności.
     */
    public class LearningSingleResponsibility : IDemo
    {
        public void Demo()
        {
            new BadInvoice { Net = 100 }.Process();

            Invoice invoice = new(100);
            decimal gross = new TaxCalculator().GetGross(invoice);
            string text = new InvoiceFormatter().Format(invoice, gross);
            new ConsoleOutput().Write(text);
        }

        // ŹLE: trzy powody do zmiany - stawka podatku, wygląd wydruku i miejsce zapisu.
        private class BadInvoice
        {
            public decimal Net { get; set; }

            public void Process()
            {
                decimal gross = Net * 1.23m;
                string text = FormattableString.Invariant($"Net: {Net}, gross: {gross}");
                Console.WriteLine(text);
            }
        }

        // DOBRZE: każda klasa robi jedną rzecz, więc można ją osobno testować i wymieniać.
        private record Invoice(decimal Net);

        private class TaxCalculator
        {
            public decimal GetGross(Invoice invoice) => invoice.Net * 1.23m;
        }

        private class InvoiceFormatter
        {
            public string Format(Invoice invoice, decimal gross) => FormattableString.Invariant($"Net: {invoice.Net}, gross: {gross}");
        }

        private class ConsoleOutput
        {
            public void Write(string text) => Console.WriteLine(text);
        }
    }
}
