using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.DesignPrinciples
{
    /*
     *  Kompozycja zamiast dziedziczenia
     *
     *  Dziedziczenie to relacja "jest" (pies jest zwierzęciem), kompozycja to relacja "ma" (samochód ma silnik).
     *  Kompozycja jest luźniejsza: części można podmieniać w trakcie działania i dowolnie łączyć.
     *
     *  Inne popularne zasady:
     *  - DRY (Don't Repeat Yourself)       - jedna wiedza w jednym miejscu. Podobny kod to nie zawsze ta sama wiedza!
     *  - KISS (Keep It Simple, Stupid)     - najprostsze rozwiązanie, które działa,
     *  - YAGNI (You Aren't Gonna Need It)  - nie pisz kodu "na zapas".
     */
    public class LearningCompositionOverInheritance : IDemo
    {
        public void Demo()
        {
            // Przy dziedziczeniu potrzeba by klas: FlyingRobot, SwimmingRobot, FlyingSwimmingRobot...
            Robot robot = new("Robot", new Walking());
            robot.Move();

            robot.Movement = new Flying(); // zmiana zachowania istniejącego obiektu
            robot.Move();
        }

        private interface IMovement
        {
            string Move();
        }

        private class Walking : IMovement
        {
            public string Move() => "walks";
        }

        private class Flying : IMovement
        {
            public string Move() => "flies";
        }

        private class Robot
        {
            private readonly string _name;

            public Robot(string name, IMovement movement)
            {
                _name = name;
                Movement = movement;
            }

            public IMovement Movement { get; set; }

            public void Move() => Console.WriteLine($"{_name} {Movement.Move()}");
        }
    }
}
