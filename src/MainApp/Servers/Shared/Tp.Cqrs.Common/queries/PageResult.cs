using Microsoft.EntityFrameworkCore;

namespace Tp.Cqrs.Common.Queries;

public record PageResultDto<TObject>(List<TObject> Payload, int PageNumber, int PageSize, int Total);

public static class PageQueryExtension
{
    public static async Task<PageResultDto<TObject>> ToPageResultAsync<TObject>(this IQueryable<TObject> query, int PageNumber, int PageSize, CancellationToken ct)
    {
        var count = await query.CountAsync(cancellationToken: ct);

        List<TObject> payload = count == 0 ? [] : await query.Skip((PageNumber-1)*PageSize).Take(PageSize).ToListAsync(ct);
        return new PageResultDto<TObject>(payload, PageNumber, PageSize, count);

    }
}