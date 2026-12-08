using MVC01.Entities;
using System.Linq.Expressions;

namespace MVC01.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>>? GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>> predicate = null!,CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerByIdAsync(int id,bool tracking = false,CancellationToken ct = default);
        
        }
}
