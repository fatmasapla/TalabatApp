using DomainLayer.Contracts_Repo_Interface;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Perisistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perisistence.Repositiories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _storeDbContext;

        public GenericRepository(StoreDbContext storeDbContext)
        {
            _storeDbContext= storeDbContext;
        }
        public async Task AddAsync(TEntity entity)
        
          => await _storeDbContext.Set<TEntity>().AddAsync(entity);


        public async Task<IEnumerable<TEntity>> GetAllAsync()

           => await _storeDbContext.Set<TEntity>().ToListAsync();

      

        public async Task<TEntity?> GetByAsync(TKey id)

            => await _storeDbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> GetByAsync(TKey id)

         => await _storeDbContext.Set<TEntity>().FindAsync(id);



        public void Remove(TEntity entity)
        
         => _storeDbContext.Set<TEntity>().Remove(entity);
        

        public void Update(TEntity entity)
        
         => _storeDbContext.Set<TEntity>().Update(entity);


        #region with specifications
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        {
            var query = _storeDbContext.Set<TEntity>();
           return await SpecificationEvaluator
                .CreateQuery(_storeDbContext.Set<TEntity>(), specifications)
                .ToListAsync();
        }

        

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
        {
            var query = _storeDbContext.Set<TEntity>();
            return await SpecificationEvaluator
                .CreateQuery(_storeDbContext.Set<TEntity>(), specifications)
                .FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications) =>
            await SpecificationEvaluator
            .CreateQuery(_storeDbContext.Set<TEntity>(), specifications)
            .CountAsync();
            
        
    }
        #endregion

    
}
