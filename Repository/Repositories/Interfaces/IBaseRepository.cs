using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interfaces
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        void Create(T data);
        void Delete(T data);
        void Edit(T data);
        IEnumerable<T> GetAll();
        T GetById(int id);
        IEnumerable<T> SearchWithConditions(Func<T, bool> predicate);
    }
}
