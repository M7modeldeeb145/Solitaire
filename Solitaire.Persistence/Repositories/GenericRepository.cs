using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Solitaire.Domain.Entities;
using Solitaire.Domain.Interfaces;
using Solitaire.Persistence.Context;
using System.Linq.Expressions;

namespace Solitaire.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : MainBaseEntity
    {
        private readonly SolitaireDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(SolitaireDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public IQueryable<T> Query(bool includeDeleted = false)
        {
            IQueryable<T> query = _dbSet;

            if (!includeDeleted)
                query = query.Where(e => !e.IsDeleted);

            return query;
        }
        // Get all (with optional filters and includes)
        public async Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            bool asNoTracking = false)
        {
            IQueryable<T> query = _dbSet.Where(e => !e.IsDeleted);

            if (predicate != null)
                query = query.Where(predicate);

            if (include != null)
                query = include(query);

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.ToListAsync();
        }

        // Get all including deleted (ignores global query filters)
        public async Task<IEnumerable<T>> GetAllWithDeletedAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            bool asNoTracking = false)
        {
            IQueryable<T> query = _dbSet.IgnoreQueryFilters();

            if (predicate != null)
                query = query.Where(predicate);

            if (include != null)
                query = include(query);

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.ToListAsync();
        }
        // Get single entity (by any condition)
        public async Task<T?> GetAsync(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            bool asNoTracking = false)
        {
            IQueryable<T> query = _dbSet.Where(e => !e.IsDeleted);

            if (include != null)
                query = include(query);

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate);
        }

        // Create
        public async Task CreateAsync(T entity)
        {
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;
            await _dbSet.AddAsync(entity);
        }

        // Update
        public void Update(T entity)
        {
            entity.UpdatedAt = DateTime.Now;
            _dbSet.Update(entity);
        }

        // Soft Delete
        public async Task SoftDeleteAsync(int id, string? deletedBy = null)
        {
            var entity = await _dbSet.FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
                throw new KeyNotFoundException($"{typeof(T).Name} with Id: {id} not found.");

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.Now;
            entity.DeletedBy = deletedBy ?? "System";

            _dbSet.Update(entity);
        }

        // Hard Delete
        public async Task HardDeleteAsync(int id)
        {
            var entity = await _dbSet.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
                throw new KeyNotFoundException($"{typeof(T).Name} with Id: {id} not found.");

            _dbSet.Remove(entity);
        }

        // Restore (undo soft delete)
        public async Task RestoreAsync(int id)
        {
            var entity = await _dbSet.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
                throw new KeyNotFoundException($"{typeof(T).Name} with Id: {id} not found.");

            entity.IsDeleted = false;
            entity.DeletedAt = null;
            entity.DeletedBy = null;

            _dbSet.Update(entity);
        }
    }
}
