using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping.Generic
{
    /*
     *  Dynamiczna tablica. Dostęp po indeksie: O(1), Add: zwykle O(1), Insert/Remove/Contains: O(n).
     *  Gdy zabraknie miejsca (Capacity), lista tworzy większą tablicę i kopiuje do niej elementy.
     */
    public class LearningLists : IDemo
    {
        private List<Galaxy> _galaxies = new()
        {
            new Galaxy() { Name = "Tadpole", MegaLightYears = 400 },
            new Galaxy() { Name = "Pinwheel", MegaLightYears = 25 },
            new Galaxy() { Name = "Milky Way", MegaLightYears = 0 },
            new Galaxy() { Name = "Andromeda", MegaLightYears = 3 }
        };

        public void Demo()
        {
            Galaxy galaxy = new () { Name = "Test Galaxy", MegaLightYears = 6969};
            _galaxies.Add(galaxy);
            _galaxies.Remove(galaxy);

            _galaxies.Insert(0, galaxy);
            _galaxies.Add(new Galaxy() { Name = "Test Galaxy 2", MegaLightYears = 1347 });

            _galaxies.RemoveAll(galaxy =>
            {
                return galaxy.Name.StartsWith("Test");
            });

            // Sort() bez argumentów wymaga, żeby element implementował IComparable - inaczej InvalidOperationException.
            _galaxies.Sort();
            _galaxies.Sort(delegate (Galaxy x, Galaxy y)
            {
                if (x.Name == null && y.Name == null) return 0;
                else if (x.Name == null) return -1;
                else if (y.Name == null) return 1;
                else return x.Name.CompareTo(y.Name);
            });

            foreach (Galaxy theGalaxy in _galaxies)
            {
                Console.WriteLine($"{theGalaxy.Name} {theGalaxy.MegaLightYears}");
            }

            DoSearchingExample();
            DoCapacityExample();
            DoModifyWhileIteratingExample();
        }

        private void DoSearchingExample()
        {
            Console.WriteLine($"Find: {_galaxies.Find(galaxy => galaxy.MegaLightYears > 10).Name}");
            Console.WriteLine($"FindIndex: {_galaxies.FindIndex(galaxy => galaxy.Name == "Pinwheel")}");
            Console.WriteLine($"Exists: {_galaxies.Exists(galaxy => galaxy.Name == "Missing")}");
        }

        private void DoCapacityExample()
        {
            // Podanie z góry spodziewanego rozmiaru oszczędza kopiowania.
            List<int> numbers = new(capacity: 100);
            numbers.AddRange(new[] { 1, 2, 3 });
            Console.WriteLine($"Count: {numbers.Count}, capacity: {numbers.Capacity}");
        }

        private void DoModifyWhileIteratingExample()
        {
            List<int> numbers = new() { 1, 2, 3, 4 };
            try
            {
                foreach (int number in numbers)
                {
                    numbers.Remove(number); // nie wolno zmieniać listy w trakcie foreach
                }
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.GetType().Name);
            }

            // Rozwiązanie: RemoveAll albo pętla for od końca.
            for (int i = numbers.Count - 1; i >= 0; i--)
            {
                if (numbers[i] % 2 == 0)
                {
                    numbers.RemoveAt(i);
                }
            }
            Console.WriteLine($"Odd: {string.Join(", ", numbers)}");
        }

        private class Galaxy : IComparable<Galaxy>
        {
            public string Name { get; set; }
            public int MegaLightYears { get; set; }

            // Domyślny porządek sortowania: ujemna - przed, 0 - równe, dodatnia - po.
            public int CompareTo(Galaxy other)
            {
                return other is null ? 1 : MegaLightYears.CompareTo(other.MegaLightYears);
            }
        }
    }
}