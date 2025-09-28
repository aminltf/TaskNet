using System.Linq.Expressions;
using TaskNet.Application.Common.Dtos.Paged;

namespace TaskNet.Application.Common.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
        => condition ? query.Where(predicate) : query;

    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query,
        string? sort, string? dir,
        IReadOnlyDictionary<string, Expression<Func<T, object>>>? map = null)
    {
        if (string.IsNullOrWhiteSpace(sort)) return query;
        var desc = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase);

        if (map != null && map.TryGetValue(sort, out var expr))
            return desc ? query.OrderByDescending(expr) : query.OrderBy(expr);

        var prop = typeof(T).GetProperty(sort,
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
        if (prop is null) return query;

        var p = Expression.Parameter(typeof(T), "x");
        var body = Expression.Convert(Expression.Property(p, prop), typeof(object));
        var lambda = Expression.Lambda<Func<T, object>>(body, p);
        return desc ? query.OrderByDescending(lambda) : query.OrderBy(lambda);
    }

    public static PageResultDto<TOut> ToPageResult<TIn, TOut>(
        this IQueryable<TIn> query,
        PageRequestDto request,
        Func<IQueryable<TIn>, IQueryable<TOut>> projector)
    {
        var size = Math.Clamp(request.Size, 1, 500);
        var skip = Math.Max(0, (request.Page - 1) * size);

        var total = query.Count();
        var items = projector(query.Skip(skip).Take(size)).ToList();

        return new PageResultDto<TOut>(items, total, request.Page, size);
    }
}
