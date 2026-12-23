using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        #region  Feild(s)
        protected readonly ApplicationDbContext _dbContext;
        #endregion

        #region Constructor(s)

        public GenericRepository(ApplicationDbContext dBContext)
        {
            _dbContext = dBContext ?? throw new ArgumentNullException(nameof(_dbContext), "ApplicationDbContext cannot be null.");

        }
        #endregion


        #region Handle Methods 
        public async Task DeleteRangeAsync(ICollection<T> entities)
        {
            foreach (var entity in entities)
            {
                _dbContext.Entry(entity).State = EntityState.Deleted;
            }
            await _dbContext.SaveChangesAsync();
        }

        public async virtual Task<IEnumerable<T>> GetAllAsync(bool AsTracking = false)
        {
            return AsTracking
                          ? await _dbContext.Set<T>().ToListAsync()
                          : await _dbContext.Set<T>().AsNoTracking().ToListAsync();

        }

        public async virtual Task<T?> GetByIdAsync(Guid id, bool AsTracking = false)
        {
            var entity = await _dbContext.Set<T>().FindAsync(id);
            if (entity == null) return null;

            if (!AsTracking)
            {
                _dbContext.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }


        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public IDbContextTransaction BeginTransaction()
        {
            return _dbContext.Database.BeginTransaction();
        }

        public void Commit()
        {
            _dbContext.Database.CommitTransaction();
        }

        public void RollBack()
        {
            _dbContext.Database.RollbackTransaction();
        }


        public async virtual Task<T> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }
        public async Task<T> Add(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            return entity;
        }
        public async Task AddRangeAsync(ICollection<T> entities)
        {
            await _dbContext.Set<T>().AddRangeAsync(entities);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbContext.Set<T>().Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateRangeAsync(ICollection<T> entities)
        {
            _dbContext.Set<T>().UpdateRange(entities);
            await _dbContext.SaveChangesAsync();
        }

        public async virtual Task DeleteAsync(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _dbContext.Database.CommitTransactionAsync();
        }

        public async Task RollBackAsync()
        {
            await _dbContext.Database.RollbackTransactionAsync();
        }

        public virtual async Task<IQueryable<T>> FilterListAsync<TKey>(
            Expression<Func<T, TKey>> orderBy,
            Expression<Func<T, bool>> searchPredicate = null,
            bool ascendenig = true)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            if (searchPredicate is not null)
            {
                query = query.Where(searchPredicate);
            }
            query = ascendenig ?
                                query.OrderBy(orderBy)
                                : query.OrderByDescending(orderBy);
            return await Task.FromResult(query);
        }

        public async Task<bool> isExists(Guid Id)
        {
            return _dbContext.Set<T>().Any(entity => EF.Property<Guid>(entity, "Id") == Id);
        }



        #endregion
    }


}
