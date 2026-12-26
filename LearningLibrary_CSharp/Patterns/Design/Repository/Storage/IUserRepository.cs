using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Patterns.Design.Repository.Storage
{
    // Zapytania specyficzne dla jednego typu trafiają do osobnego interfejsu.
    public interface IUserRepository : IRepository<User>
    {
        User FindByEmail(string email);
    }
}
