using WorldAPI.Model;

namespace WorldAPI.Repository.IRepository
{
    public interface IStatesRepository: IGenericRepository<States>
    {
        //Task Create(States entity);
        //Task<List<States>> GetAll();
        //Task<States> GetById(int id);


        Task Update(States entity);

        //Task<bool> Delete(States entity);

        ////Task Save();

        //bool IsStateExists(string name);

        //Task Save();
    }


    
}


