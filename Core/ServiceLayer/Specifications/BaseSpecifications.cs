using DomainLayer.Contracts_Repo_Interface;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specifications
{
    public abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public Expression<Func<TEntity, bool>> Criteria { get; }
        protected BaseSpecifications(Exception<Func<TEntity,bool>>? CriteriaExpression)
        {
            Criteria = CriteriaExpression;

        }

        #region
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        protected void AddInclud(Expression<Func<TEntity,Object>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }
        #endregion

        #region Storting

        public Expression<Func<TEntity, Object>> OrderBy { get; private set; }

        protected void AddOrderBy(Expression<Func<TEntity, Object>> orderBy) => orderBy = orderBy;
         
        public Expression<Func<TEntity, Object>> OrderByDescending { get; private set; }

        protected void AddOrderByDecending(Expression<Func<TEntity, Object>> orderByDecending) => orderByDecending = orderByDecending;



        #endregion



        #region pagination
        public int Take { get; private set; }
        public int Skip { get; private set; }
        public int IsPaginated { get; private set; }

        protected void ApplyPagination(int pageSize,int pageIndex)
        {
            IsPaginated =true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;
        }

        #endregion

    }
}
