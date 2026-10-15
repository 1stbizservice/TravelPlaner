using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.EF.OrderExtension.Types;
using TP.EF.OrderExtension.Types;

namespace Tp.Cqrs.Common.Queries;
public interface IQuerySort<TEntity>
{
    public abstract IReadOnlyList<SortTerm> SortTerms {get;}
    public abstract IReadOnlyDictionary<string, ISortSpec<TEntity>> SortMaps {get;}
}
public class QuerySortValidator<TEntity> : AbstractValidator<IQuerySort<TEntity>>
{
    public QuerySortValidator()
    {
        RuleFor(x=>x.SortTerms).Must(term=> term.Count == 0 || term.Select(x=>x.Category).Distinct(StringComparer.OrdinalIgnoreCase).Count() == term.Count);
        RuleForEach(x=>x.SortTerms).Must((query, term)=> query.SortMaps.Keys.Contains(term.Category, StringComparer.OrdinalIgnoreCase));
    }
}