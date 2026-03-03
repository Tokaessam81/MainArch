using MainArch.Application.Interfaces;
using MainArch.Domain.Specifications;
using MainArch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Infrastructure.persistence
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _dbcontext;

        public GenericRepository(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        // ===== CREATE / UPDATE / DELETE =====

        public async Task CreateAsync(T entity)
        {
            await _dbcontext.Set<T>().AddAsync(entity);
        }

        public async Task CreateRangeAsync(IReadOnlyList<T> entities)
        {
            await _dbcontext.Set<T>().AddRangeAsync(entities);
        }

        public Task Update(T entity)
        {
            _dbcontext.Set<T>().Update(entity);
            return Task.CompletedTask;
        }

        public Task Delete(T entity)
        {
            _dbcontext.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }

        public Task DeleteRange(IReadOnlyList<T> entities)
        {
            _dbcontext.Set<T>().RemoveRange(entities);
            return Task.CompletedTask;
        }

        // ===== READ =====

        public IReadOnlyList<T?> GetAllSpecification(ISpecification<T> spec, out int count)
        {
            return ApplyQuery(spec, out count).AsNoTracking().ToList();
        }

        public async Task<T?> GetByIdSpecificationAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
        {
            return await ApplyQuery(spec, out _).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.Set<T>().FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.Set<T>().AsNoTracking().Where(predicate).ToListAsync(cancellationToken);
        }
        public async Task<T?> FirstOrDefaultAsync(
    Expression<Func<T, bool>> predicate,
    Func<IQueryable<T>, IQueryable<T>> include,
    bool asNoTracking = false)
        {
            IQueryable<T> query = _dbcontext.Set<T>();

            if (asNoTracking)
                query = query.AsNoTracking();

            query = include(query);

            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbcontext.Set<T>().AnyAsync(predicate);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontext.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
        }

        // ===== COUNT =====

        public async Task<int> CountAsync(ISpecification<T>? spec = null)
        {
            IQueryable<T> query = _dbcontext.Set<T>();
            if (spec != null)
            {
                query = SpecificationEvaluator<T>.GetQuery(query, spec, out _);
            }
            return await query.CountAsync();
        }
        public async Task<int> CountAsync(Expression<Func<T, bool>> predicate, ISpecification<T>? spec = null)
        {
            IQueryable<T> query = _dbcontext.Set<T>();

            if (spec != null)
                query = SpecificationEvaluator<T>.GetQuery(query, spec, out _);

            if (predicate != null)
                query = query.Where(predicate);

            return await query.CountAsync();
        }

        // ===== SUM =====
        public async Task<decimal> SumAsync(Expression<Func<T, decimal>> selector,ISpecification<T>? spec = null)
        {
            IQueryable<T> query = _dbcontext.Set<T>();

            if (spec != null)
            {
                query = SpecificationEvaluator<T>.GetQuery(query, spec, out _);
            }

            return await query.SumAsync(selector);
        }

        // ===== PRIVATE =====

        private IQueryable<T> ApplyQuery(ISpecification<T> spec, out int count)
        {
            return SpecificationEvaluator<T>.GetQuery(_dbcontext.Set<T>(), spec, out count);
        }
    }

}
