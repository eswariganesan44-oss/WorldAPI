using WorldAPI.Data;
using WorldAPI.Model;

namespace WorldAPI.Repository.IRepository
{
    public interface ICountryRepository : IGenericRepository<Country>
    {
       
        Task Update(Country entity);

        
    }
}
