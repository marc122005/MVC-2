using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangement.Repositories.Classes
{
    public class GeneraicRepository<TEntity> : IGeneraicRepository<TEntity> where TEntity : BaseEntity<int>
    {
        protected readonly GymDBContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GeneraicRepository(GymDBContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        // Override this in a child repository to add Include(...) for navigation properties
        protected virtual IQueryable<TEntity> Query(bool tracking)
        {
            return tracking ? _dbSet : _dbSet.AsNoTracking();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken cancellationToken = default)
        {
            return await Query(tracking).ToListAsync(cancellationToken);
        }

        public Task<TEntity?> GetByIdAsync(int id, bool tracking = false, CancellationToken cancellationToken = default)
        {
            return Query(tracking).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken cancellationToken = default)
        {
            return Query(tracking).FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _dbSet.AnyAsync(predicate, cancellationToken);
        }

        public Task<int> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Add(entity);
            return _context.SaveChangesAsync(cancellationToken);
        }

        public Task<int> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Update(entity);
            return _context.SaveChangesAsync(cancellationToken);
        }

        public Task<int> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Remove(entity);
            return _context.SaveChangesAsync(cancellationToken);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
