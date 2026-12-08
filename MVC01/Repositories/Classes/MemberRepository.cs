using Microsoft.EntityFrameworkCore;
using MVC01.Contexts;
using MVC01.Entities;
using MVC01.Repositories.Interfaces;
using MVC01.ViewModels.Members;
using System.Linq.Expressions;

namespace MVC01.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member> , IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext): base(dbContext) 
        {
            _dbContext = dbContext;
        }


        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        => Set.AsNoTracking().Where(m=> m.Id == memberId)
            .Select(m => m.Photo)
            .FirstOrDefaultAsync();
    }
}
