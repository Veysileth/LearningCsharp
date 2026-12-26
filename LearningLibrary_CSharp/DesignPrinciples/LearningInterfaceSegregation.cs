using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.DesignPrinciples
{
    /*
     *  I w SOLID - Interface Segregation Principle (zasada segregacji interfejsów)
     *
     *  Kilka małych interfejsów jest lepszych niż jeden duży.
     *  Klasa nie powinna być zmuszana do implementowania metod, których nie potrzebuje.
     *  Przykład z .NET: IReadOnlyList<T> (tylko odczyt) obok IList<T>.
     */
    public class LearningInterfaceSegregation : IDemo
    {
        public void Demo()
        {
            IBadMachine badPrinter = new BadPrinter();
            try
            {
                badPrinter.Scan();
            }
            catch (NotSupportedException e)
            {
                Console.WriteLine(e.GetType().Name);
            }

            PrintReport(new Printer());
            PrintReport(new Copier());
        }

        // Metoda prosi tylko o to, czego potrzebuje.
        private void PrintReport(IPrinter printer) => printer.Print("report");

        // ŹLE: zwykła drukarka musi udawać, że skanuje.
        private interface IBadMachine
        {
            void Print(string text);

            void Scan();
        }

        private class BadPrinter : IBadMachine
        {
            public void Print(string text) => Console.WriteLine(text);

            public void Scan() => throw new NotSupportedException();
        }

        // DOBRZE: każda klasa wybiera swoje umiejętności.
        private interface IPrinter
        {
            void Print(string text);
        }

        private interface IScanner
        {
            string Scan();
        }

        private class Printer : IPrinter
        {
            public void Print(string text) => Console.WriteLine($"Printer: {text}");
        }

        private class Copier : IPrinter, IScanner
        {
            public void Print(string text) => Console.WriteLine($"Copier: {text}");

            public string Scan() => "scanned";
        }
    }
}
