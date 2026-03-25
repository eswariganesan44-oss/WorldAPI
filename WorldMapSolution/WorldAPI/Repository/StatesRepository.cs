using Microsoft.EntityFrameworkCore;
using WorldAPI.Data;
using WorldAPI.Model;
using WorldAPI.Repository.IRepository;

namespace WorldAPI.Repository
{
    public class StatesRepository :GenericRepository<States> ,IStatesRepository
    {

        private readonly ApplicationDbContext _dbContext;

        //controllers dependency injection
        public StatesRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        

        public async Task Update(States entity)
        {
            _dbContext.States.Update(entity);
            //await Save();
           await _dbContext.SaveChangesAsync();
        }

        
    }
}
