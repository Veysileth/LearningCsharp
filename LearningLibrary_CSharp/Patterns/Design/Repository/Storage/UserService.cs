using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Patterns.Design.Repository.Storage
{
    // Logika biznesowa - zna tylko interfejs repozytorium.
    public class UserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public User Register(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required", nameof(email));
            }

            if (_repository.FindByEmail(email) is not null)
            {
                throw new InvalidOperationException("Email is already taken");
            }

            return _repository.Add(new User(0, email));
        }
    }
}
