using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Persistence_Layer.Repositories.Implementation;

public class ReadRepository<TEntity> : IReadRepository<TEntity> where TEntity : class
{
    private readonly ApplicationDbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;
    public ReadRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<TEntity>();
    }
    public async Task<List<TEntity>?> GetAllAsync(Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, object>>? orderBy = null)
    {
        if (predicate != null && orderBy != null)
        {
            return await _dbSet.Where(predicate).OrderBy(orderBy).ToListAsync();
        }
        else if (predicate != null && orderBy == null)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
        else if (orderBy != null && predicate == null)
        {
            return await _dbSet.OrderBy(orderBy).ToListAsync();
        }
        return await _dbSet.ToListAsync();
    }

    public async Task<TEntity?> GetFirstAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate);
    }
}