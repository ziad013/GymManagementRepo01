using MVC01.Entities;
using MVC01.ViewModels.Members;
using System.Linq.Expressions;

namespace MVC01.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);

    }
}

