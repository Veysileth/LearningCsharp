using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Patterns.Design.Repository.Storage
{
    // Zwraca gotowe kolekcje, a nie IQueryable - inaczej szczegóły bazy wyciekałyby poza repozytorium.
    public interface IRepository<T>
    {
        T GetById(int id);

        IReadOnlyList<T> GetAll();

        T Add(T item);

        bool Remove(int id);
    }
}
