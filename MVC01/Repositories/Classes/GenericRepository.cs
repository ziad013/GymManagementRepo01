using Microsoft.EntityFrameworkCore;
using MVC01.Contexts;
using MVC01.Entities;
using MVC01.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC01.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> Set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            Set = _dbContext.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await Set.AsNoTracking().ToListAsync(ct);
        }

        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return Set.FindAsync([id],ct).AsTask();
        }

        public async Task<TEntity?> FirstOrDefaultAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? Set : Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await Set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Remove(entity);
            return await SaveAsync(ct);
        }

       

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null ? await Set.CountAsync(ct): await Set.CountAsync(predicate, ct);
        }
    }
}
