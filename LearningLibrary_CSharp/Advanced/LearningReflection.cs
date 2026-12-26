using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced
{
    /*
     *  Refleksja - badanie i używanie typów w trakcie działania programu.
     *  Korzystają z niej serializatory, kontenery DI i frameworki testowe.
     *  Wady: jest wolniejsza, a błędy (np. literówka w nazwie) wychodzą dopiero w runtime.
     */
    public class LearningReflection : IDemo
    {
        public void Demo()
        {
            DoTypeExample();
            DoMembersExample();
            DoCreateAndInvokeExample();
            DoPrivateFieldExample();
            DoGenericExample();
            DoFindImplementationsExample();
            DoFastDelegateExample();
        }

        private void DoTypeExample()
        {
            object text = "text";
            Console.WriteLine($"{typeof(string) == text.GetType()}"); // typeof - z nazwy typu, GetType - z obiektu
            Type type = typeof(Person);
            Console.WriteLine($"{type.Name}, class: {type.IsClass}, base: {type.BaseType.Name}");
            Console.WriteLine($"Is IComparable: {typeof(IComparable).IsAssignableFrom(typeof(int))}");
        }

        private void DoMembersExample()
        {
            Person person = new("John");
            foreach (PropertyInfo property in typeof(Person).GetProperties())
            {
                Console.WriteLine($"{property.PropertyType.Name} {property.Name} = {property.GetValue(person)}");
            }
        }

        private void DoCreateAndInvokeExample()
        {
            object person = Activator.CreateInstance(typeof(Person), "Jane");
            MethodInfo method = typeof(Person).GetMethod(nameof(Person.Greet));
            Console.WriteLine(method.Invoke(person, new object[] { "Hello" }));

            try
            {
                method.Invoke(person, new object[] { null });
            }
            catch (TargetInvocationException e) // wyjątek z metody jest opakowany
            {
                Console.WriteLine($"{e.GetType().Name}: {e.InnerException.GetType().Name}");
            }
        }

        private void DoPrivateFieldExample()
        {
            // Da się obejść hermetyzację, ale taki kod łatwo się psuje przy zmianach w klasie.
            Person person = new("John");
            FieldInfo field = typeof(Person).GetField("_secret", BindingFlags.NonPublic | BindingFlags.Instance);
            Console.WriteLine($"Private: {field.GetValue(person)}");
        }

        private void DoGenericExample()
        {
            Type open = typeof(List<>);
            Type closed = open.MakeGenericType(typeof(int));
            var list = (List<int>)Activator.CreateInstance(closed);
            list.Add(1);
            Console.WriteLine($"{closed.GetGenericArguments()[0].Name}, {list.Count}");
        }

        private void DoFindImplementationsExample()
        {
            // Tak można wykrywać wtyczki albo automatycznie rejestrować klasy w kontenerze DI.
            IEnumerable<string> names = Assembly.GetExecutingAssembly().GetTypes()
                .Where(type => typeof(IPlugin).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface)
                .Select(type => type.Name)
                .OrderBy(name => name);
            Console.WriteLine($"Plugins: {string.Join(", ", names)}");
        }

        private void DoFastDelegateExample()
        {
            // Przy wielu wywołaniach warto raz zamienić MethodInfo na delegat.
            MethodInfo method = typeof(Math).GetMethod(nameof(Math.Max), new[] { typeof(int), typeof(int) });
            Func<int, int, int> max = method.CreateDelegate<Func<int, int, int>>();
            Console.WriteLine($"Max: {max(1, 2)}");
        }

        private interface IPlugin
        {
        }

        private class FirstPlugin : IPlugin
        {
        }

        private class SecondPlugin : IPlugin
        {
        }

        private class Person
        {
            private readonly string _secret = "secret";

            public Person(string name) => Name = name;

            public string Name { get; }

            public int SecretLength => _secret.Length;

            public string Greet(string greeting)
            {
                if (greeting is null) throw new ArgumentNullException(nameof(greeting));
                return $"{greeting}, {Name}";
            }
        }
    }
}
