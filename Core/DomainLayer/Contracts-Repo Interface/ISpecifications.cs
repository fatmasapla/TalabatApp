using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts_Repo_Interface
{
    public interface ISpecifications<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        public Expression<Func<TEntity,bool>>Criteria { get; }
        public List<Exception<Func<TEntity, object>>> IncludeExpressions { get; }

        Expression<Func<TEntity, Object>> OrderBy { get; }

        Expression<Func<TEntity, Object>> OrderByDescending { get; }

        int Take { get; }
        int Skip { get; }
        bool IsPaginated { get; }
    }
}
