using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearningCsharpLibrary.Fundamentals.Classes.Utensils;

namespace LearningCsharpLibrary.Fundamentals
{
    public class LearningInterfaces : IDemo, INotable, ITestableInterface, IEquatable<LearningInterfaces>
    {
        public string Note { get; } = "represent additional features of a class. I'd call it an \"is\" relationship, like in \"Foo is disposable\", hence the IDisposable interface in C#.";
        public string Name { get; set; } //ITestableInterface
        public string SubName { get; set; }  //ITestableInterface : ITestableSubInterface

        public void Test() //ITestableInterface
        {
            Console.WriteLine("Test");
        }

        public static bool operator ==(LearningInterfaces learningInterfaces1, LearningInterfaces learningInterfaces2)
        {
            // Operator powinien być zgodny z Equals i obsługiwać null.
            return learningInterfaces1 is null ? learningInterfaces2 is null : learningInterfaces1.Equals(learningInterfaces2);
        }

        public static bool operator !=(LearningInterfaces learningInterfaces1, LearningInterfaces learningInterfaces2)
        {
            return !(learningInterfaces1 == learningInterfaces2);
        }

        public void SubTest() //ITestableInterface : ITestableSubInterface
        {
            Console.WriteLine("SubTest");
        }

        public void Demo()
        {
            DoPolymorphismExample();
            DoExplicitImplementationExample();
            DoDefaultImplementationExample();
            DoEqualityExample();
        }

        private void DoPolymorphismExample()
        {
            // Przez zmienną typu interfejsu widać tylko składowe tego interfejsu.
            ITestableInterface testable = new LearningInterfaces { Name = "name" };
            testable.Test();
            testable.SubTest(); // odziedziczone z ITestableSubInterface
        }

        private void DoExplicitImplementationExample()
        {
            // Dwa interfejsy z metodą o tej samej nazwie - jawna implementacja je rozdziela.
            Report report = new();
            ((IPrinter)report).Write();
            ((IFileWriter)report).Write();
            // report.Write(); - nie skompiluje się, metoda jest dostępna tylko przez interfejs
        }

        private void DoDefaultImplementationExample()
        {
            // Domyślna implementacja (C# 8) też jest dostępna wyłącznie przez interfejs.
            IPrinter printer = new Report();
            printer.WriteTwice();
        }

        private void DoEqualityExample()
        {
            LearningInterfaces first = new() { Name = "a" };
            LearningInterfaces second = new() { Name = "a" };
            Console.WriteLine($"==: {first == second}, ReferenceEquals: {ReferenceEquals(first, second)}, == null: {first == null}");
        }

        private interface IPrinter
        {
            void Write();

            void WriteTwice()
            {
                Write();
                Write();
            }
        }

        private interface IFileWriter
        {
            void Write();
        }

        private class Report : IPrinter, IFileWriter
        {
            void IPrinter.Write() => Console.WriteLine("Printer");

            void IFileWriter.Write() => Console.WriteLine("File");
        }

        public bool Equals(LearningInterfaces other)
        {
            if (other is null) return false;
            return (Note, Name, SubName).Equals((other.Note, other.Name, other.SubName));
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as LearningInterfaces);
        }

        // Równe obiekty muszą mieć równy hash, inaczej nie zadziałają w Dictionary i HashSet.
        public override int GetHashCode()
        {
            return HashCode.Combine(Note, Name, SubName);
        }
    }

    internal interface ITestableInterface : ITestableSubInterface
    {
        string Name { get; set; }

        void Test();
    }

    internal interface ITestableSubInterface
    {
        string SubName { get; set; }

        void SubTest();
    }
}