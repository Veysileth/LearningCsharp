using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  LINQ - zapytania do kolekcji (LINQ to Objects), baz danych, XML itd.
     *
     *  Wykonanie odroczone (zapytanie rusza dopiero przy iteracji): Where, Select, OrderBy, GroupBy, Take...
     *  Wykonanie natychmiastowe: ToList, ToArray, ToDictionary, Count, Sum, First, Any...
     */
    public class LearningLINQ : IDemo, INotable
    {
        public string Note { get; } = "IEnumerable<T> runs delegates in memory, IQueryable<T> translates expression trees (e.g. to SQL).";

        private List<string> _List = new() {"a", "b", "c"};

        private readonly List<Employee> _employees = new()
        {
            new Employee(1, "Anna", 1, 9000),
            new Employee(2, "Bartek", 1, 7000),
            new Employee(3, "Celina", 2, 8000),
            new Employee(4, "Darek", null, 5000)
        };

        private readonly List<Department> _departments = new()
        {
            new Department(1, "IT"),
            new Department(2, "HR"),
            new Department(3, "Marketing")
        };

        public void Demo()
        {
            Print(_List);
            Example1();
            Example2();
            DoDeferredExecutionExample();
            DoFilterAndSortExample();
            DoElementOperatorsExample();
            DoAggregationExample();
            DoGroupByExample();
            DoJoinExample();
            DoLeftJoinExample();
            DoSelectManyExample();
            DoSetOperatorsExample();
            DoPagingExample();
        }

        public void Example1()
        {
            string[] words = { "a", "b", "word", "text" };
            var vs = from word in words
                     let length = word.Length
                     where length > 2
                     orderby word
                     //select word.ToUpper();
                     select new { word, word.Length };
            Print(vs);

            // To samo w składni metod - kompilator i tak zamienia na nią składnię zapytań.
            Print(words.Where(word => word.Length > 2)
                       .OrderBy(word => word)
                       .Select(word => new { word, word.Length }));
        }

        public void Example2()
        {
            Dictionary<string, ConsoleColor> colorMap = new()
            {
                ["Error"] = ConsoleColor.Red,
                ["Warning"] = ConsoleColor.Yellow,
                ["Information"] = ConsoleColor.Green,
                ["Verbose"] = ConsoleColor.White,
            };

            var val = colorMap.FirstOrDefault(prop => prop.Value == ConsoleColor.Green);
            Console.WriteLine(val);
        }

        private void DoDeferredExecutionExample()
        {
            List<int> numbers = new() { 1, 2, 3 };
            IEnumerable<int> query = numbers.Where(number => number > 1);
            List<int> snapshot = query.ToList();

            numbers.Add(4);

            Console.WriteLine($"Query: {string.Join(", ", query)}");       // widzi nowy element
            Console.WriteLine($"Snapshot: {string.Join(", ", snapshot)}"); // nie widzi
        }

        private void DoFilterAndSortExample()
        {
            // Kolejne OrderBy zastąpiłoby poprzednie sortowanie - do drugiego kryterium służy ThenBy.
            Print(_employees.Where(employee => employee.Salary >= 7000)
                            .OrderBy(employee => employee.DepartmentId)
                            .ThenByDescending(employee => employee.Salary)
                            .Select(employee => employee.Name));

            object[] mixed = { 1, "a", 2, "b" };
            Console.WriteLine($"OfType<int>: {string.Join(", ", mixed.OfType<int>())}"); // Cast<int> rzuciłby wyjątek
        }

        private void DoElementOperatorsExample()
        {
            // First          - pierwszy, wyjątek gdy brak
            // FirstOrDefault - pierwszy, wartość domyślna gdy brak
            // Single         - dokładnie jeden, wyjątek gdy brak lub więcej niż jeden
            Console.WriteLine(_employees.First(employee => employee.DepartmentId == 1).Name);
            Console.WriteLine(_employees.FirstOrDefault(employee => employee.Id == 100) is null);
            try
            {
                _ = _employees.Single(employee => employee.DepartmentId == 1);
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void DoAggregationExample()
        {
            Console.WriteLine($"Sum: {_employees.Sum(e => e.Salary)}, max: {_employees.Max(e => e.Salary)}, average: {_employees.Average(e => e.Salary)}");

            // Any kończy na pierwszym trafieniu, dlatego jest lepsze niż Count() > 0.
            Console.WriteLine($"Any > 8000: {_employees.Any(e => e.Salary > 8000)}, all > 8000: {_employees.All(e => e.Salary > 8000)}");

            // Aggregate - dowolne "zwijanie" kolekcji do jednej wartości.
            Console.WriteLine($"Product: {new[] { 1, 2, 3, 4 }.Aggregate(1, (result, number) => result * number)}");
        }

        private void DoGroupByExample()
        {
            // IGrouping to kolekcja z dodatkową właściwością Key.
            foreach (IGrouping<int?, Employee> group in _employees.GroupBy(employee => employee.DepartmentId))
            {
                Console.WriteLine($"Department {group.Key?.ToString() ?? "none"}: {string.Join(", ", group.Select(e => e.Name))}");
            }

            // ToLookup działa podobnie, ale od razu; brakujący klucz daje pustą kolekcję zamiast wyjątku.
            ILookup<int?, Employee> lookup = _employees.ToLookup(employee => employee.DepartmentId);
            Console.WriteLine($"Department 100: {lookup[100].Count()} employees");
        }

        private void DoJoinExample()
        {
            // Inner join - bez Darka (brak działu) i bez Marketingu (brak pracowników).
            Print(from employee in _employees
                  join department in _departments on employee.DepartmentId equals department.Id
                  select $"{employee.Name} works in {department.Name}");
        }

        private void DoLeftJoinExample()
        {
            // Left join: join ... into + DefaultIfEmpty.
            Print(from employee in _employees
                  join department in _departments on employee.DepartmentId equals department.Id into matched
                  from department in matched.DefaultIfEmpty()
                  select $"{employee.Name}: {department?.Name ?? "no department"}");
        }

        private void DoSelectManyExample()
        {
            // SelectMany spłaszcza kolekcję kolekcji.
            string[] sentences = { "first sentence", "second one" };
            Print(sentences.SelectMany(sentence => sentence.Split(' ')));
        }

        private void DoSetOperatorsExample()
        {
            int[] first = { 1, 2, 2, 3 };
            int[] second = { 3, 4 };
            Console.WriteLine($"Distinct: {string.Join(", ", first.Distinct())}");
            Console.WriteLine($"Union: {string.Join(", ", first.Union(second))}");
            Console.WriteLine($"Concat: {string.Join(", ", first.Concat(second))}"); // zachowuje duplikaty
            Console.WriteLine($"Intersect: {string.Join(", ", first.Intersect(second))}");
            Console.WriteLine($"Except: {string.Join(", ", first.Except(second))}");
            Console.WriteLine($"Zip: {string.Join(", ", first.Zip(second, (a, b) => a * b))}");
        }

        private void DoPagingExample()
        {
            const int page = 2;
            const int pageSize = 3;
            IEnumerable<int> result = Enumerable.Range(1, 10).Skip((page - 1) * pageSize).Take(pageSize);
            Console.WriteLine($"Page {page}: {string.Join(", ", result)}");
        }

        private void Print<T>(IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }

        private record Employee(int Id, string Name, int? DepartmentId, decimal Salary);

        private record Department(int Id, string Name);
    }
}
