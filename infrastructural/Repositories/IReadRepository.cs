using System.Linq.Expressions;

namespace Persistence_Layer.Repositories;

public interface IReadRepository<TEntity> where TEntity : class
{
    Task<List<TEntity>?> GetAllAsync(Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, object>>? orderBy = null);
    
    Task<TEntity?> GetFirstAsync(Expression<Func<TEntity, bool>> predicate);
}