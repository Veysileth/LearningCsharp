using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Classes
{
    /*
     *  Klasa statyczna:
     *  - nie można utworzyć jej instancji (new) ani po niej dziedziczyć,
     *  - może zawierać wyłącznie statyczne składowe,
     *  - jest jedynym miejscem, w którym można definiować metody rozszerzające.
     *
     *  Nie może implementować interfejsów, dlatego nie ma tu IDemo.
     */
    public static class LearningStaticClasses
    {
        // const - wartość wstawiana w miejsce użycia podczas kompilacji.
        public const double Pi = 3.14;

        // static readonly - wartość ustalana raz, w trakcie działania programu.
        public static readonly DateTime LoadedAt;

        // Stan statyczny jest wspólny dla całej aplikacji - uwaga na wielowątkowość.
        private static int _counter;

        // Konstruktor statyczny: bez parametrów i modyfikatora dostępu.
        // Uruchamia się raz, przed pierwszym użyciem klasy.
        static LearningStaticClasses()
        {
            LoadedAt = DateTime.Now;
            Console.WriteLine("Static constructor");
        }

        public static int Next()
        {
            return ++_counter;
        }

        public static void Demo()
        {
            Console.WriteLine($"Next: {Next()}");
            Console.WriteLine($"Next: {Next()}");
            Console.WriteLine($"Pi: {Pi}, loaded: {LoadedAt <= DateTime.Now}");
        }
    }
}
