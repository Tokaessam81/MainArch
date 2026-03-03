using Microsoft.EntityFrameworkCore.Query;
using MainArch.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Domain.Specifications
{
    public class BaseSpecifications<T> : ISpecification<T> where T : class
    {
        public Expression<Func<T, bool>>? Criteria { get; set; }
        public List<Expression<Func<T, object>>> Includes { get; set; }
            = new List<Expression<Func<T, object>>>();
        public List<Func<IQueryable<T>, IIncludableQueryable<T, object>>> ThenIncludes
        { get; set; } = new List<Func<IQueryable<T>, IIncludableQueryable<T, object>>>();

        public Expression<Func<T, object>> OrderBy { get; set; }
        public Expression<Func<T, object>> OrderByDesc { get; set; }
        public Expression<Func<T, object>> ThenBy { get; set; }
        public Expression<Func<T, object>> ThenByDesc { get; set; }
        public int Skip { get; set; } 
        public int Take { get; set; } 
        public bool IsPaginationEnabled { get; set; } = false;
        public BaseSpecifications()
        {
        }
        public BaseSpecifications(Expression<Func<T, bool>> criteriaExpression)
        {
            Criteria = criteriaExpression;
        }
        public void AddOrderBy(Expression<Func<T, object>> OrderByExpression)
        {
            OrderBy = OrderByExpression;
        }
        public void AddOrderByDesc(Expression<Func<T, object>> OrderByDescExpression)
        {
            OrderByDesc = OrderByDescExpression;
        }
        public void AddThenBy(Expression<Func<T, object>> ThenByExpression)
        {
            OrderBy = ThenByExpression;
        }
        public void AddThenByDesc(Expression<Func<T, object>> ThenByDescExpression)
        {
            OrderByDesc = ThenByDescExpression;
        }
        public void AddPagination(int skip,int take)
        {
            IsPaginationEnabled = true;
            Skip= skip;
            Take= take;
        }


    }
}
