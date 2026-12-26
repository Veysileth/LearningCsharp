using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.DesignPrinciples
{
    /*
     *  L w SOLID - Liskov Substitution Principle (zasada podstawienia Liskov)
     *
     *  Obiekt klasy pochodnej musi dać się użyć wszędzie tam, gdzie oczekiwana jest klasa bazowa,
     *  bez psucia działania programu. Klasa pochodna nie może wymagać więcej ani obiecywać mniej niż bazowa.
     *  Sygnał ostrzegawczy: NotSupportedException w nadpisanej metodzie lub sprawdzanie typu przez "is".
     */
    public class LearningLiskovSubstitution : IDemo
    {
        public void Demo()
        {
            // Matematycznie kwadrat jest prostokątem, ale zachowuje się inaczej niż prostokąt.
            Console.WriteLine($"Rectangle: {ResizeAndGetArea(new BadRectangle())}");
            Console.WriteLine($"Square: {ResizeAndGetArea(new BadSquare())}");

            IShape[] shapes = { new Rectangle(5, 4), new Square(4) };
            foreach (IShape shape in shapes)
            {
                Console.WriteLine($"{shape.GetType().Name}: {shape.Area}");
            }
        }

        private int ResizeAndGetArea(BadRectangle rectangle)
        {
            rectangle.Width = 5;
            rectangle.Height = 4;
            return rectangle.Width * rectangle.Height; // każdy spodziewa się 20
        }

        private class BadRectangle
        {
            public virtual int Width { get; set; }
            public virtual int Height { get; set; }
        }

        // ŹLE: ustawienie wysokości po cichu zmienia szerokość.
        private class BadSquare : BadRectangle
        {
            public override int Width { get => base.Width; set => base.Width = base.Height = value; }
            public override int Height { get => base.Height; set => base.Width = base.Height = value; }
        }

        // DOBRZE: wspólne jest tylko to, co naprawdę działa tak samo.
        private interface IShape
        {
            int Area { get; }
        }

        private record Rectangle(int Width, int Height) : IShape
        {
            public int Area => Width * Height;
        }

        private record Square(int Side) : IShape
        {
            public int Area => Side * Side;
        }
    }
}
