using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;
using WorldAPI.Model;

namespace WorldAPI.Repository.IRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task Create(T entity);

        Task Delete(T entity);
        Task<List<T>> GetAll();

        Task<T> Get(int id);

        bool IsRecordExists(Expression<Func<T, bool>> condition);

        //Task Update(T entity);



        Task Save();

       

    }
}
