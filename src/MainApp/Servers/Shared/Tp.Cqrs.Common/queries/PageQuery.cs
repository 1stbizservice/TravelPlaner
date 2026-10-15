using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.EF.OrderExtension.Types;
using TP.EF.OrderExtension.Types;

namespace Tp.Cqrs.Common.Queries;

public interface IQueryPage
{
    public abstract int PageNumber{get;}
    public abstract int PageSize{get;}
}

public class QueryPageValidator : AbstractValidator<IQueryPage>
{
    public QueryPageValidator()
    {
        RuleFor(x=>x.PageNumber).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
        RuleFor(x=>x.PageSize).GreaterThanOrEqualTo(10).LessThanOrEqualTo(100);
    }
}
