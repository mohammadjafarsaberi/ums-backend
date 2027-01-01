using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.EntityFrameworkCore;
using UMS.Dtos;
using UMS.Dtos.Reponses;

namespace UMS.Services;

internal static class PaginationExtensions
{
    public static async Task<PagedResponse<TResponse>?> ToPagedResponseAsync<TEntity, TResponse>(
        this IOrderedQueryable<TEntity> source, QueryRequest query, HttpRequest request,
        Func<TEntity, TResponse> map, CancellationToken cancellationToken)
    {
        var page = query.PageNumber;
        var size = query.PageSize;
        var total = await source.CountAsync(cancellationToken);
        var lastPage = Math.Max(1, (int)((total + (long)size - 1) / size));

        var offset = ((long)page - 1) * size;

        if (offset >= total)
            return null;

        var rows = await source.Skip((int)offset).Take(size).ToListAsync(cancellationToken);
        if (rows.Count == 0)
            return null;

        var data = rows.Select(map).ToList();
        var path = UriHelper.BuildAbsolute(request.Scheme, request.Host, request.PathBase, request.Path);

        string PageUrl(int number)
        {
            var parameters = new QueryBuilder();
            foreach (var parameter in request.Query.Where(parameter =>
                !string.Equals(parameter.Key, "page", StringComparison.OrdinalIgnoreCase)))
            {
                parameters.Add(parameter.Key, parameter.Value.Select(value => value ?? string.Empty));
            }

            parameters.Add("page", number.ToString(System.Globalization.CultureInfo.InvariantCulture));
            return path + parameters.ToQueryString();
        }

        return new(
            Data: data,
            Total: total,
            PerPage: size,
            CurrentPage: page,
            LastPage: lastPage,
            FirstPageUrl: PageUrl(1),
            LastPageUrl: PageUrl(lastPage),
            NextPageUrl: page < lastPage ? PageUrl(page + 1) : null,
            PrevPageUrl: page > 1 ? PageUrl(page - 1) : null,
            Path: path,
            From: offset + 1,
            To: offset + data.Count);
    }
}
