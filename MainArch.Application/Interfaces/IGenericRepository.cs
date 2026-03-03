using MainArch.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // ===== CREATE / UPDATE / DELETE =====
        Task CreateAsync(T entity);
        Task CreateRangeAsync(IReadOnlyList<T> entities);

        Task Update(T entity);
        Task Delete(T entity);
        Task DeleteRange(IReadOnlyList<T> entities);

        // ===== READ =====
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        IReadOnlyList<T?> GetAllSpecification(ISpecification<T> spec, out int count);
        Task<T?> GetByIdSpecificationAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<T?> FirstOrDefaultAsync(
    Expression<Func<T, bool>> predicate,
    Func<IQueryable<T>, IQueryable<T>> include,
    bool asNoTracking = false);


        // ===== COUNT =====
        Task<int> CountAsync(ISpecification<T>? spec = null);
        Task<int> CountAsync(Expression<Func<T, bool>> predicate, ISpecification<T>? spec = null);
        // ===== SUM =====
        Task<decimal> SumAsync(Expression<Func<T, decimal>> selector,ISpecification<T>? spec = null
   );
    }

}
