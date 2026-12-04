using MVC01.Contexts;
using MVC01.Entities;
using MVC01.Repositories.Interfaces;

namespace MVC01.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }


    }
}
