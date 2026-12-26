using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearningCsharpLibrary.Patterns.Design.Repository.Storage;
using Xunit;

namespace LearningCsharp.Tests
{
    /*
     *  Atrapy (test doubles) zastępują prawdziwe zależności. Dlatego klasy powinny przyjmować interfejsy.
     *  - Stub - zwraca przygotowane odpowiedzi,
     *  - Fake - działająca, uproszczona wersja (np. InMemoryUserRepository),
     *  - Mock - dodatkowo sprawdza, czy i jak został wywołany.
     *
     *  Zwykle tworzy się je biblioteką (Moq, NSubstitute). Tu są napisane ręcznie, żeby było widać, jak działają.
     */
    public class LearningTestDoubles
    {
        private readonly RepositoryMock _repository = new();
        private readonly UserService _service;

        // xUnit tworzy nowy obiekt klasy dla KAŻDEGO testu, więc konstruktor służy do wspólnego przygotowania.
        // Sprzątanie po teście: zaimplementuj IDisposable.
        public LearningTestDoubles()
        {
            _service = new UserService(_repository);
        }

        [Fact]
        public void Register_NewEmail_AddsUser()
        {
            User user = _service.Register("john@example.com");

            Assert.Equal("john@example.com", user.Email);
            Assert.Equal(1, _repository.AddCalls);
        }

        [Fact]
        public void Register_TakenEmail_ThrowsAndDoesNotAdd()
        {
            _repository.UserToFind = new User(1, "john@example.com");

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(() => _service.Register("john@example.com"));

            Assert.Equal("Email is already taken", exception.Message);
            Assert.Equal(0, _repository.AddCalls);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void Register_EmptyEmail_Throws(string email)
        {
            Assert.Throws<ArgumentException>(() => _service.Register(email));
        }

        [Fact]
        public void Register_WithFakeRepository_SavesUser()
        {
            InMemoryUserRepository fake = new();

            User user = new UserService(fake).Register("john@example.com");

            Assert.Equal(user, fake.GetById(user.Id));
            Assert.Single(fake.GetAll());
        }

        private class RepositoryMock : IUserRepository
        {
            public User UserToFind { get; set; }
            public int AddCalls { get; private set; }

            public User FindByEmail(string email) => UserToFind;

            public User Add(User item)
            {
                AddCalls++;
                return item;
            }

            // Testowany kod nie powinien ich używać - wyjątek od razu to pokaże.
            public User GetById(int id) => throw new NotSupportedException();

            public IReadOnlyList<User> GetAll() => throw new NotSupportedException();

            public bool Remove(int id) => throw new NotSupportedException();
        }
    }
}
