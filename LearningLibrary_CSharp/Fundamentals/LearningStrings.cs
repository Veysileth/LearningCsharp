using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  string jest typem referencyjnym, ale porównuje się go po wartości.
     *  Jest niemodyfikowalny: każda "zmiana" tworzy nowy obiekt.
     */
    public class LearningStrings : IDemo
    {
        public void Demo()
        {
            DoImmutabilityExample();
            DoCommonMethodsExample();
            DoLiteralsExample();
            DoFormattingExample();
            DoComparingExample();
            DoStringBuilderExample();
            DoInterningExample();
        }

        private void DoImmutabilityExample()
        {
            string text = "text";
            text.ToUpper(); // wynik przepada
            Console.WriteLine(text);
            text = text.ToUpper();
            Console.WriteLine(text);
        }

        private void DoCommonMethodsExample()
        {
            string text = "  one,two,,three ";
            string trimmed = text.Trim();

            Console.WriteLine(string.Join("|", trimmed.Split(',')));
            Console.WriteLine(string.Join("|", trimmed.Split(',', StringSplitOptions.RemoveEmptyEntries)));
            Console.WriteLine($"{trimmed.IndexOf("two")}, {trimmed.Contains("three")}, {trimmed.Replace(",,", ",")}, {trimmed[..3]}");
            Console.WriteLine($"[{"5".PadLeft(3, '0')}], [{"a".PadRight(3)}]");
            Console.WriteLine($"{string.IsNullOrEmpty("")}, {string.IsNullOrWhiteSpace("  ")}");
        }

        private void DoLiteralsExample()
        {
            string escaped = "C:\\folder\t\"quoted\"";
            string verbatim = @"C:\folder ""quoted""";  // bez sekwencji ucieczki, może mieć wiele linii
            string name = "John";
            string interpolated = $"Hi {name}, {{braces}}";
            Console.WriteLine(escaped);
            Console.WriteLine(verbatim);
            Console.WriteLine(interpolated);
        }

        private void DoFormattingExample()
        {
            // Wynik zależy od kultury: 1234,5 po polsku, 1234.5 po angielsku.
            // Dane dla ludzi - kultura użytkownika. Dane dla maszyn (pliki, API) - InvariantCulture.
            CultureInfo invariant = CultureInfo.InvariantCulture;
            Console.WriteLine(1234.5.ToString("N2", invariant));
            Console.WriteLine(0.25.ToString("P0", invariant));
            Console.WriteLine(255.ToString("X"));
            Console.WriteLine(new DateTime(2024, 1, 31).ToString("yyyy-MM-dd", invariant));
            Console.WriteLine($"[{"left",-8}][{"right",8}]"); // wyrównanie do kolumny
        }

        private void DoComparingExample()
        {
            // Ordinal porównuje kody znaków - dla identyfikatorów, ścieżek i kluczy.
            Console.WriteLine($"==: {"a" == "A"}");
            Console.WriteLine($"IgnoreCase: {"a".Equals("A", StringComparison.OrdinalIgnoreCase)}");
            // Nie porównuj przez ToLower() - tworzy zbędne obiekty i zależy od kultury (tureckie i).
        }

        private void DoStringBuilderExample()
        {
            // Łączenie przez += w pętli kopiuje za każdym razem cały napis: O(n^2).
            // StringBuilder dopisuje do bufora. Dla kilku stałych elementów wystarczy zwykłe + lub $"".
            StringBuilder builder = new();
            for (int i = 1; i <= 5; i++)
            {
                builder.Append(i).Append(',');
            }
            builder.Length--; // usuwa ostatni przecinek
            builder.Insert(0, "[").AppendLine("]").Append("end");
            Console.WriteLine(builder.ToString());
        }

        private void DoInterningExample()
        {
            // Jednakowe literały to w pamięci jeden obiekt, napisy tworzone w trakcie działania - nie.
            string literal = "abc";
            string created = new(new[] { 'a', 'b', 'c' });
            Console.WriteLine($"==: {literal == created}, same object: {ReferenceEquals(literal, created)}");
            Console.WriteLine($"Interned: {ReferenceEquals(literal, string.Intern(created))}");
        }
    }
}
