using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorys
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetByFilter(Func<T, bool> filter, string[] Includes = null);
        Task<T> GetById(int Id, string[] Includes = null);
        Task<IEnumerable<T>> GetAll(string[] Includes = null);

        Task<bool> SaveRange(List<T>  arrayEntity);
        Task<bool> Save(T entity);

        Task<bool> Delete(int id);

        Task<bool>DeleteRange(List<T> items);
    }
}