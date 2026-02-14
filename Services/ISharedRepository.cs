using System.Linq.Expressions;

namespace HolixCMSDynamic.Services
{
    public interface ISharedRepository<TEntity> where TEntity : class
    {
        Task<IEnumerable<TResult>> ListAsync<TResult>(
            IEnumerable<Expression<Func<TEntity, bool>>>? filters = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            //Expression<Func<TEntity, TResult>>? selector = null,
            params Expression<Func<TEntity, object>>[] includes
        );

        Task CreateAsync(TEntity entity);

        Task UpdateAsync(TEntity entity);

        Task DeleteAsync(int id);

        Task<TEntity?> FindByAsync(
            Expression<Func<TEntity, bool>> predicate, // filters
            params Expression<Func<TEntity, object>>[] includes // inner join
        );
    }
}
