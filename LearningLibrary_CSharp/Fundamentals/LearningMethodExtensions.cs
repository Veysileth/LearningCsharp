using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Metoda rozszerzająca to statyczna metoda wywoływana tak, jakby należała do rozszerzanego typu.
     *  - musi być w niezagnieżdżonej, niegenerycznej klasie statycznej, a pierwszy parametr ma słowo this,
     *  - widzi tylko publiczne (dostępne) składowe typu,
     *  - metoda instancyjna o pasującej sygnaturze zawsze wygrywa z rozszerzającą,
     *  - trzeba dodać using przestrzeni nazw, w której jest zdefiniowana.
     */
    public class LearningMethodExtensions : IDemo
    {
        public void Demo()
        {
            LearningMethodExtensions learningMethodExtensions = new();
            int test = learningMethodExtensions.Test();
            Console.WriteLine($"Test: {test}");

            // Kompilator zamienia oba zapisy na to samo wywołanie.
            Console.WriteLine("some long text".Truncate(4));
            Console.WriteLine(LearningMethodExtensionsExtension.Truncate("some long text", 4));

            // Można wywołać na null, bo to zwykła metoda statyczna.
            string nullText = null;
            Console.WriteLine($"IsEmpty on null: {nullText.IsEmpty()}");

            // Rozszerzenie interfejsu działa dla wszystkich jego implementacji - tak zbudowany jest LINQ.
            Console.WriteLine($"List: {string.Join(", ", new List<int> { 1, 2, 3, 4 }.EverySecond())}");
            Console.WriteLine($"Array: {string.Join(", ", new[] { "a", "b", "c" }.EverySecond())}");

            // Rozszerzenie typu wyliczeniowego, który sam nie może mieć metod.
            Console.WriteLine($"Is Sunday weekend: {DayOfWeek.Sunday.IsWeekend()}");

            Console.WriteLine($"Instance method wins: {learningMethodExtensions.GetName()}");
        }

        public string GetName() => "instance";
    }

    public static class LearningMethodExtensionsExtension
    {
        public static int Test(this LearningMethodExtensions learningMethodExtensions)
        {
            return 1;
        }

        // Nigdy nie zostanie wybrana przy zapisie obiekt.GetName().
        public static string GetName(this LearningMethodExtensions learningMethodExtensions) => "extension";

        public static string Truncate(this string text, int maxLength)
        {
            return text.Length <= maxLength ? text : text.Substring(0, maxLength) + "...";
        }

        public static bool IsEmpty(this string text) => string.IsNullOrEmpty(text);

        public static IEnumerable<T> EverySecond<T>(this IEnumerable<T> items)
        {
            return items.Where((_, index) => index % 2 == 0);
        }

        public static bool IsWeekend(this DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;
    }
}
