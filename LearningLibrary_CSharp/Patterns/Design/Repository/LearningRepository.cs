using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearningCsharpLibrary.Patterns.Design.Repository.Storage;

namespace LearningCsharpLibrary.Patterns.Design.Repository
{
    /*
     *  Repozytorium udaje kolekcję obiektów i ukrywa, skąd pochodzą dane (baza, plik, API, pamięć).
     *  Logika biznesowa nie zna SQL, a w testach można podstawić wersję w pamięci.
     *
     *  Uwaga: DbContext z Entity Framework sam jest już repozytorium (DbSet) i Unit of Work (SaveChanges),
     *  więc dodatkowa warstwa nie zawsze ma sens.
     */
    public class LearningRepository : IDemo, IDesignPattern
    {
        public static LevelScale UsageFrequency { get; } = LevelScale.High;
        public static LevelScale Hardness { get; } = LevelScale.MediumLow;

        public void Demo()
        {
            IUserRepository repository = new InMemoryUserRepository();
            UserService service = new(repository);

            User user = service.Register("john@example.com");
            Console.WriteLine($"Registered: {user}");

            try
            {
                service.Register("JOHN@example.com");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }

            Console.WriteLine($"Users: {repository.GetAll().Count}");
            Console.WriteLine($"Removed: {repository.Remove(user.Id)}, found: {repository.GetById(user.Id) is not null}");
        }
    }
}
