using System.Linq.Expressions;
using TP.EF.OrderExtension.Types;

namespace Tp.EF.OrderExtension.Types;

public interface ISortSpec<TEntity>
{
    public IOrderedQueryable<TEntity> First(IQueryable<TEntity> query,  bool Asc = true);
    public IOrderedQueryable<TEntity> Next(IOrderedQueryable<TEntity> query,  bool Asc = true);

}

public class SortSpec<TEntity, TKey>(Expression<Func<TEntity, TKey>> selectorExp): ISortSpec<TEntity>
{
    public IOrderedQueryable<TEntity> First(IQueryable<TEntity> query,  bool Asc = true)
    {
        return Asc ? query.OrderBy(selectorExp) : query.OrderByDescending(selectorExp);
    }
    public IOrderedQueryable<TEntity> Next(IOrderedQueryable<TEntity> query,  bool Asc = true)
    {
        return Asc ? query.ThenBy(selectorExp) : query.ThenByDescending(selectorExp);
    }
}


