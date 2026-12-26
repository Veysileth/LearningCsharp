using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Patterns.Design.Repository.Storage
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly Dictionary<int, User> _users = new();
        private int _lastId;

        public User GetById(int id) => _users.GetValueOrDefault(id);

        public IReadOnlyList<User> GetAll() => _users.Values.ToList();

        public User Add(User item)
        {
            User added = item with { Id = ++_lastId }; // identyfikator nadaje magazyn, tak jak baza danych
            _users.Add(added.Id, added);
            return added;
        }

        public bool Remove(int id) => _users.Remove(id);

        public User FindByEmail(string email)
        {
            return _users.Values.FirstOrDefault(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase));
        }
    }
}
