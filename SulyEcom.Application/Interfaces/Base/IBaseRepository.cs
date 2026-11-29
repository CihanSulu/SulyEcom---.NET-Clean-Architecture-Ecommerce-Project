using SulyEcom.Application.DTO.Base;
using System.Linq.Expressions;

namespace SulyEcom.Application.Interfaces.Base
{
    public interface IBaseRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? expression = null);
        Task<PagedResult<T>> GetAllAsync(PaginationParams paginationParams, Expression<Func<T, bool>>? expression = null);
        Task<int> CountAsync(Expression<Func<T, bool>> expression);
        T? Where(Expression<Func<T, bool>> expression);
        ValueTask<T?> GetByIdAsync(int id);
        ValueTask<bool> AnyAsync(Expression<Func<T, bool>> expression);
        ValueTask AddAsync(T entity);
        void Update(T entity);
        void HardDelete(T entity);
        void Delete(T entity);
    }
}
