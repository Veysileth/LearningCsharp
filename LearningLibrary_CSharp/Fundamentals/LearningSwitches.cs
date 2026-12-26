using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Instrukcja switch (statement) wykonuje kod, wyrażenie switch (expression) zwraca wartość.
     *  https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/pattern-matching
     */
    public class LearningSwitches : IDemo
    {
        public void Demo()
        {
            DoStatementExample(1);
            DoStatementExample(3);

            Console.WriteLine($"Saturday: {GetDayType(DayOfWeek.Saturday)}");
            Console.WriteLine($"-5: {DescribeTemperature(-5)}, 20: {DescribeTemperature(20)}");
            Console.WriteLine($"Rock vs scissors: {PlayRockPaperScissors("rock", "scissors")}");

            object[] shapes = { new Circle(1), new Rectangle(2, 2), new Rectangle(2, 3), "text", null };
            foreach (object shape in shapes)
            {
                Console.WriteLine(DescribeShape(shape));
            }

            DoNoMatchExample();
        }

        private void DoStatementExample(int number)
        {
            switch (number)
            {
                case 1:
                case 2: // kilka etykiet dla jednego bloku
                    Console.WriteLine("One or two");
                    break; // C# nie pozwala "przelecieć" do kolejnego case...
                case 3:
                    Console.WriteLine("Three");
                    goto case 1; // ...trzeba to zapisać jawnie
                default:
                    Console.WriteLine("Other");
                    break;
            }
        }

        // Wzorzec stałej i logiczny (or). "_" to odpowiednik default.
        private string GetDayType(DayOfWeek day) => day switch
        {
            DayOfWeek.Saturday or DayOfWeek.Sunday => "weekend",
            _ => "working day"
        };

        // Wzorce relacyjne (C# 9). Gałęzie są sprawdzane od góry, wygrywa pierwsza pasująca.
        private string DescribeTemperature(int celsius) => celsius switch
        {
            < 0 => "freezing",
            >= 0 and < 15 => "cold",
            >= 15 and < 25 => "nice",
            _ => "hot"
        };

        // Wzorzec krotki - decyzja na podstawie kilku wartości.
        private string PlayRockPaperScissors(string first, string second) => (first, second) switch
        {
            ("rock", "scissors") or ("paper", "rock") or ("scissors", "paper") => "first wins",
            var (a, b) when a == b => "draw",
            _ => "second wins"
        };

        private string DescribeShape(object shape) => shape switch
        {
            Circle { Radius: 1 } => "unit circle",                                      // wzorzec właściwości
            Circle circle => $"circle with radius {circle.Radius}",                     // wzorzec typu
            Rectangle(var width, var height) when width == height => $"square {width}", // pozycyjny + when
            Rectangle(var width, var height) => $"rectangle {width}x{height}",
            null => "null",
            not null => $"unknown: {shape.GetType().Name}"
        };

        private void DoNoMatchExample()
        {
            int number = 5;
            try
            {
                // Kompilator ostrzega (CS8509), gdy wyrażenie nie obsługuje wszystkich wartości.
    #pragma warning disable CS8509
                _ = number switch { 1 => "one" };
    #pragma warning restore CS8509
            }
            catch (System.Runtime.CompilerServices.SwitchExpressionException e)
            {
                Console.WriteLine(e.GetType().Name);
            }
        }

        // Rekordy (C# 9) z parametrami pozycyjnymi dostają automatycznie metodę Deconstruct.
        private record Circle(double Radius);

        private record Rectangle(double Width, double Height);
    }
}
