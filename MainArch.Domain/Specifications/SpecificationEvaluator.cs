using Microsoft.EntityFrameworkCore;
using MainArch.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Domain.Specifications
{
    public static class SpecificationEvaluator<TEntity> where TEntity : class
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> sequence, ISpecification<TEntity> spec, out int count)
        {
            var query = sequence; 
            if (spec.Criteria is not null) 
            {
                query = query.Where(spec.Criteria); 
            }

            count = query.Count();

            if (spec.OrderBy is not null)
            {
                if (spec.ThenBy is not null)
                {
                    query = query.OrderBy(spec.OrderBy).ThenBy(spec.ThenBy); 
                }
                else if (spec.ThenByDesc is not null)
                {
                    query = query.OrderBy(spec.OrderBy).ThenByDescending(spec.ThenByDesc); 
                }
                else
                {
                    query = query.OrderBy(spec.OrderBy); 
                }
            }
            else if (spec.OrderByDesc is not null)
            {
                if (spec.ThenBy is not null)
                {
                    query = query.OrderByDescending(spec.OrderByDesc).ThenBy(spec.ThenBy);
                }
                else if (spec.ThenByDesc is not null)
                {
                    query = query.OrderByDescending(spec.OrderByDesc).ThenByDescending(spec.ThenByDesc); 
                }
                else
                {
                    query = query.OrderByDescending(spec.OrderByDesc); 
                }
            }

            if (spec.IsPaginationEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            query = spec.Includes.Aggregate(query, (currentQuery, includesExpressions) => currentQuery.Include(includesExpressions));
          
            foreach (var thenInclude in spec.ThenIncludes)
                query = thenInclude(query);
            return query;
        }
    }
}
