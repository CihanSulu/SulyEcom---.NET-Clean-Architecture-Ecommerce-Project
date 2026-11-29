using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Interfaces;
using SulyEcom.Persistence.DataAccess.Context;
using System.Linq.Expressions;

namespace SulyEcom.Persistence.DataAccess.Repositories.Base
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly AppDbContext _Db;
        DbSet<T> _dbSet;
        public BaseRepository(AppDbContext Db)
        {
            _Db = Db;
            _dbSet = _Db.Set<T>();  
        }

        public async ValueTask AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public async ValueTask<bool> AnyAsync(Expression<Func<T, bool>> expression) => await _dbSet.AnyAsync(expression);
        public void HardDelete(T entity) => _dbSet.Remove(entity);
        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? expression)
        {
            var query = _dbSet.AsQueryable();
            if (expression is not null)
            {
                query = query.Where(expression);
            }
            return await query.AsNoTracking().ToListAsync();
        }
        public async Task<PagedResult<T>> GetAllAsync(PaginationParams paginationParams, Expression<Func<T, bool>>? expression)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );
            var query = _dbSet.AsNoTracking();
            if(expression != null)
            {
                query = query.Where(expression);
            }
            var gridifyResult = await query.GridifyAsync(gridifyQuery);

            return new PagedResult<T>
            {
                Items = gridifyResult.Data.ToList(), 
                TotalItems = gridifyResult.Count, 
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }
        public async ValueTask<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public void Update(T entity) => _dbSet.Update(entity);
        public T? Where(Expression<Func<T, bool>> expression) => _dbSet.Where(expression).FirstOrDefault();
        public void Delete(T entity)
        {
            if (entity is not IBaseEntity baseEntity)
                throw new InvalidOperationException($"{typeof(T).Name} soft delete desteklemiyor (is_deleted kolonu yok). HardDelete kullanın.");

            baseEntity.IsDeleted = true;
            _dbSet.Update(entity);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> expression) => await _dbSet.CountAsync(expression);
        
    }
}
