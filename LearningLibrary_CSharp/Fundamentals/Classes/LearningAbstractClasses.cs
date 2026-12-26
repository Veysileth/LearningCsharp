using LearningCsharpLibrary.Fundamentals.Classes.Utensils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Classes
{
    /*
     *  Klasa abstrakcyjna:
     *  - nie można utworzyć jej instancji, ale może mieć konstruktor, pola i gotowe metody,
     *  - metoda abstract nie ma ciała i MUSI zostać nadpisana, virtual ma ciało i MOŻE zostać nadpisana.
     *
     *  Klasa abstrakcyjna czy interfejs? Dziedziczyć można po jednej klasie, a interfejsów implementować wiele.
     *  Klasa abstrakcyjna - wspólny kod i stan spokrewnionych typów. Interfejs - sama umiejętność.
     */
    public class LearningAbstractClasses : DerivativeAbstractClass, IDemo
    {
        public LearningAbstractClasses(string name) : base(name)
        {
        }

        public override string GetSummary()
        {
            return $"Summary of {Name}";
        }

        public void Demo()
        {
            // new DerivativeAbstractClass("name"); - nie skompiluje się
            DerivativeAbstractClass item = new LearningAbstractClasses("name");
            Console.WriteLine(item.GetSummary());

            Shape[] shapes = { new Square(2), new Circle(1) };
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.Describe());
            }
        }

        private abstract class Shape
        {
            public abstract double Area { get; }

            public virtual string Name => "shape";

            // Gotowa metoda korzystająca ze składowych, które dostarczą klasy pochodne (wzorzec Template Method).
            public string Describe() => $"{Name}: {Math.Round(Area, 2)}";
        }

        private class Square : Shape
        {
            private readonly double _side;

            public Square(double side) => _side = side;

            public override double Area => _side * _side;

            public override string Name => "square";
        }

        // sealed - po tej klasie nie można już dziedziczyć.
        private sealed class Circle : Shape
        {
            private readonly double _radius;

            public Circle(double radius) => _radius = radius;

            public override double Area => Math.PI * _radius * _radius;
        }
    }
}
