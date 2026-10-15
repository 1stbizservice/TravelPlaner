using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;
using Tp.EF.OrderExtension.Types;
using TP.EF.OrderExtension.Types;

namespace Tp.EF.OrderExtension;


public static class OrderByExtension
{
    public static IOrderedQueryable<TEntity> ApplySort<TEntity, TDefaulSpecKey>(this IQueryable<TEntity> query
        , IReadOnlyList<SortTerm> terms
        , IReadOnlyDictionary<string, ISortSpec<TEntity>> sortMaps
        , Expression<Func<TEntity, TDefaulSpecKey>> defaultSpec )
    {
        IOrderedQueryable<TEntity>? orderedQuery = null;
        //just in case
        var SortableCategories = sortMaps.Keys;
        if (terms.FirstOrDefault(t=> !SortableCategories.Contains(t.Category, StringComparer.OrdinalIgnoreCase)) is  SortTerm notSortable  )
        {
            throw new Exception($"found not sortable category {notSortable.Category}");
        }
        foreach(var term in terms)
        {
            var spec =  sortMaps[term.Category];

            orderedQuery = orderedQuery is null ? spec.First(query, term.Asc) : spec.Next(orderedQuery, term.Asc);
        }
        orderedQuery ??= query.OrderBy(defaultSpec);
        return orderedQuery;
    }
}
