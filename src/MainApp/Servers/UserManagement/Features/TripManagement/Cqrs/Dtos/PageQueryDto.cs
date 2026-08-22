using System.Collections.Frozen;
using FluentValidation;
using Tp.Contracts;

namespace Tp.Cqrs.Common.Dtos;

public interface IPageQuery<TEntity>
{
    int PageNumber { get; }
    int PageSize { get; }
    IReadOnlyList<SortTerm> Sorts { get; }

    public abstract FrozenDictionary<string, ISortSpec<TEntity>> SortMaps { get; }
}

public class PageQueryValidator<TQuery, TEntity> : AbstractValidator<TQuery> where TQuery : IPageQuery<TEntity>

{
    public PageQueryValidator()
    {
        RuleFor(x=>x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(100);
        RuleFor(x=>x.PageSize)
            .GreaterThanOrEqualTo(10)
            .LessThanOrEqualTo(100);
        RuleFor(x=>x.Sorts).Must(s=>s is null || s.Select(t=>t.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count() == s.Count);
        RuleForEach(x => x.Sorts)
                .Must((query, term) => query.SortMaps.ContainsKey(term.Key));

    }
}





