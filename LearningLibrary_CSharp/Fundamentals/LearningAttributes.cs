using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.ProgrammingConcepts.Attributes
{
    /*
     *  Atrybut to metadane dołączone do kodu. Sam nic nie robi - ktoś musi go odczytać, zwykle przez refleksję.
     *  Końcówkę "Attribute" przy użyciu można pominąć.
     */
    public class LearningAttributes : IDemo
    {
        public void Demo()
        {
            ClassWithCustomAttribute classWithCustomAttribute = new ();
            PrintCustomAttributeInfo(typeof(ClassWithCustomAttribute));
            DoValidationExample();
            DoBuiltInAttributesExample();
        }

        private void DoValidationExample()
        {
            // Tak w uproszczeniu działa walidacja modeli w ASP.NET Core.
            Product product = new() { Name = "A", Price = 500 };
            foreach (var property in typeof(Product).GetProperties())
            {
                var range = (RangeAttribute)Attribute.GetCustomAttribute(property, typeof(RangeAttribute));
                if (range is not null && property.GetValue(product) is int value && (value < range.Min || value > range.Max))
                {
                    Console.WriteLine($"{property.Name}: {value} is not between {range.Min} and {range.Max}");
                }
            }
        }

        [AttributeUsage(AttributeTargets.Property)]
        private class RangeAttribute : Attribute
        {
            // Argumentami atrybutu mogą być tylko stałe, typeof i tablice z nich.
            public RangeAttribute(int min, int max)
            {
                Min = min;
                Max = max;
            }

            public int Min { get; }
            public int Max { get; }
        }

        private class Product
        {
            public string Name { get; set; }

            [Range(1, 100)]
            public int Price { get; set; }
        }

        private void DoBuiltInAttributesExample()
        {
            LogDebug("Visible only in Debug build");
            LogWithCaller("Message");
            Console.WriteLine($"Flags: {Permissions.Read | Permissions.Write}");
        }

        // Conditional - bez symbolu DEBUG kompilator usuwa wywołania tej metody.
        [System.Diagnostics.Conditional("DEBUG")]
        private void LogDebug(string message) => Console.WriteLine(message);

        // CallerMemberName - kompilator wstawia nazwę metody wywołującej.
        private void LogWithCaller(string message, [System.Runtime.CompilerServices.CallerMemberName] string caller = null)
        {
            Console.WriteLine($"{caller}: {message}");
        }

        // Flags - wartości można łączyć operatorem |, dlatego są potęgami dwójki.
        [Flags]
        private enum Permissions
        {
            None = 0,
            Read = 1,
            Write = 2,
            Delete = 4
        }

        [System.AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
        private class CustomAttribute : Attribute
        {
            private string _name;
            public double version;

            public CustomAttribute(string name)
            {
                _name = name;
                version = 1.0;
            }

            public string GetName()
            {
                return _name;
            }
        }

        private void PrintCustomAttributeInfo(Type type)
        {
            System.Attribute[] attrs = System.Attribute.GetCustomAttributes(type);  // Reflection.

            // Displaying output.
            foreach (Attribute attr in attrs)
            {
                if (attr is CustomAttribute a)
                {
                    System.Console.WriteLine("   {0}, version {1:f}", a.GetName(), a.version);
                }
            }
        }

        [CustomAttribute("Name", version = 1.0)]
        private class ClassWithCustomAttribute
        {
            private CustomAttribute GetAttribute()
            {
                CustomAttribute MyAttribute = (CustomAttribute)Attribute.GetCustomAttribute(typeof(ClassWithCustomAttribute), typeof(CustomAttribute));

                if (MyAttribute == null)
                {
                    Console.WriteLine("The attribute was not found.");
                    return null;
                }

                return MyAttribute;
            }
        }
    }
}