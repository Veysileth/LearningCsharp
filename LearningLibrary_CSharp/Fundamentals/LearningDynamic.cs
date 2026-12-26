using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CSharp.RuntimeBinder;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  dynamic - kompilator nie sprawdza składowych, robi to dopiero runtime (błąd: RuntimeBinderException).
     *  Zastosowania: COM (np. Excel), JSON bez modelu, współpraca z językami dynamicznymi.
     *
     *  dynamic       - słowo kluczowe: "sprawdź w runtime"
     *  ExpandoObject - gotowy obiekt, do którego można dodawać składowe
     *  DynamicObject - klasa bazowa do własnej obsługi brakujących składowych
     */
    // INFO: https://stackoverflow.com/questions/3565481/differences-between-expandoobject-dynamicobject-and-dynamic
    public class LearningDynamic : IDemo
    {
        public void Demo()
        {
            DynamicKeyword();
            DoTypeChangeExample();
            DoExpandoObjectExample();
            DoOverloadExample();
        }

        private void DoTypeChangeExample()
        {
            // var ma stały typ ustalony przy kompilacji, dynamic może zmieniać typ wartości.
            dynamic value = 1;
            Console.WriteLine($"{value.GetType().Name}: {value + 1}");
            value = "a";
            Console.WriteLine($"{value.GetType().Name}: {value + 1}");
        }

        private void DoExpandoObjectExample()
        {
            dynamic person = new ExpandoObject();
            person.Name = "John";
            person.Greet = (Func<string>)(() => $"Hi, I'm {person.Name}");
            Console.WriteLine(person.Greet());

            // Pod spodem to słownik.
            IDictionary<string, object> properties = person;
            properties["Age"] = 20;
            Console.WriteLine($"Age: {person.Age}, has City: {properties.ContainsKey("City")}");
        }

        private void DoOverloadExample()
        {
            // Dla object przeciążenie wybiera kompilator, dla dynamic - runtime, według faktycznego typu.
            object asObject = "text";
            dynamic asDynamic = "text";
            Console.WriteLine(Describe(asObject));
            Console.WriteLine(Describe(asDynamic));
        }

        private string Describe(object value) => "object overload";

        private string Describe(string value) => "string overload";

        private class MyOwnCustomDynamicType : DynamicObject
        {
            Dictionary<string, object> properties = new Dictionary<string, object>();

            public override bool TryGetMember(GetMemberBinder binder, out object result)
            {
                if (properties.ContainsKey(binder.Name))
                {
                    result = properties[binder.Name];
                    return true;
                }
                else
                {
                    result = "I'm sorry, there are no cookies in this jar!";
                    return true; // false oznacza "nie obsłużono" i kończy się RuntimeBinderException
                }
            }

            public override bool TrySetMember(SetMemberBinder binder, object value)
            {
                properties[binder.Name] = value;
                return true;
            }

            public override bool TryInvokeMember(InvokeMemberBinder binder, object[] args, out object result)
            {
                if (properties.TryGetValue(binder.Name, out object member) && member is Delegate method)
                {
                    result = method.DynamicInvoke(args);
                    return true;
                }

                result = null;
                return false;
            }
        }

        public void DynamicKeyword()
        {
            dynamic runtimeBinding = new object();
            try
            {
                runtimeBinding.ItWillTriggerRuntimeBinderException();
            }
            catch (RuntimeBinderException e)
            {
                Console.WriteLine(e.Message);
            }

            dynamic customDynamic = new MyOwnCustomDynamicType();
            Console.WriteLine(customDynamic.FieldThatDoesntExist);

            customDynamic.Name = "custom";                                      // TrySetMember
            customDynamic.Join = (Func<string, string, string>)((a, b) => a + b);
            Console.WriteLine($"{customDynamic.Name}, {customDynamic.Join("a", "b")}"); // TryGetMember, TryInvokeMember
        }
    }
}
