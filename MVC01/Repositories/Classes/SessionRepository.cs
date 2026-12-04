using MVC01.Contexts;
using MVC01.Entities;
using MVC01.Repositories.Interfaces;

namespace MVC01.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
