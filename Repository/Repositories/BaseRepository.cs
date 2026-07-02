using Domain.Entities;
using Repository.Data;
using Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        public void Create(T data)
        {
            AppDbContext<T>.datas.Add(data);
        }

        public void Delete(T data)
        {
            AppDbContext<T>.datas.Remove(data);
        }

        public void Edit(T data)
        {
            int index = AppDbContext<T>.datas.FindIndex(x=> x.Id == data.Id);
            AppDbContext<T>.datas[index] = data;
        }

        public IEnumerable<T> GetAll()
        {
            return AppDbContext<T>.datas;
        }

        public T GetById(int id)
        {
            return AppDbContext<T>.datas.FirstOrDefault(m=>m.Id==id);
        }

        public IEnumerable<T> SearchWithConditions(Func<T, bool> predicate)
        {
            return AppDbContext<T>.datas.Where(predicate).ToList();
        }
    }
}
