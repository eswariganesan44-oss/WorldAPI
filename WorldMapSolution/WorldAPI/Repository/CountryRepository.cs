using Microsoft.EntityFrameworkCore;
using WorldAPI.Data;
using WorldAPI.Model;
using WorldAPI.Repository.IRepository;

namespace WorldAPI.Repository
{
    public class CountryRepository : GenericRepository<Country>,ICountryRepository
    {
        private readonly ApplicationDbContext _dbContext;

        //controllers dependency injection
        public CountryRepository(ApplicationDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }
       
      
        public async Task Update(Country entity)
        {
           _dbContext.Countries.Update(entity);
            //_dbContext SaveChanges();
            await Save();
        }

       
        

        
    }
}
