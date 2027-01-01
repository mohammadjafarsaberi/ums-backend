using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using UMS.Dtos;
using UMS.Dtos.Reponses;

namespace UMS.Services;

internal static class DynamicQueryExtensions
{
    public static async Task<ActionResult<PagedResponse<TResponse>>> ToPageResultAsync<TEntity, TResponse>(
        this IQueryable<TEntity> source, IModel model, ControllerBase controller, QueryRequest query,
        Func<TEntity, TResponse> map, CancellationToken cancellationToken) where TEntity : class
    {
        var entityType = model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} is not mapped in EF Core.");
        var primaryKey = entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException("Dynamic pagination requires a primary key.");
        var parameter = Expression.Parameter(typeof(TEntity), "entity");
        var fields = GetQueryFields<TEntity, TResponse>(entityType, parameter);
        var keySelectors = primaryKey.Properties.Select(property =>
            CreateSelector<TEntity>(Expression.Call(
                typeof(EF), nameof(EF.Property),
                [property.ClrType], parameter, Expression.Constant(property.Name)), parameter));

        source = source.AsNoTracking();
        if (query.Search is { } search && !string.IsNullOrWhiteSpace(search))
            source = ApplySearch(source, fields.Values, parameter, search);

        if (!TryApplyFilters(source, controller.Request.Query, fields, out var filtered, out var invalidFilter))
            return ValidationError(invalidFilter, "Invalid filter field, operator, or value.");

        if (!TryApplySort(filtered, query.SortBy, fields, keySelectors, out var ordered, out var invalidSort))
            return ValidationError("sort", $"Invalid sort field '{invalidSort}'.");

        var page = await ordered.ToPagedResponseAsync(query, controller.Request, map, cancellationToken);
        return page is null
            ? controller.Ok(new ApiResponse<TResponse>([]))
            : controller.Ok(page);

        ActionResult ValidationError(string field, string message)
        {
            controller.ModelState.AddModelError(field, message);
            return controller.ValidationProblem(controller.ModelState);
        }
    }

    private static Dictionary<string, Expression<Func<TEntity, object>>> GetQueryFields<TEntity, TResponse>(
        IEntityType entityType, ParameterExpression parameter)
    {
        var fields = new Dictionary<string, Expression<Func<TEntity, object>>>(StringComparer.OrdinalIgnoreCase);
        foreach (var responseProperty in typeof(TResponse).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (responseProperty.GetCustomAttribute<JsonIgnoreAttribute>()?.Condition == JsonIgnoreCondition.Always ||
                entityType.FindProperty(responseProperty.Name)?.PropertyInfo is not { } property ||
                property.PropertyType != responseProperty.PropertyType)
            {
                continue;
            }

            var name = responseProperty.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
                ?? JsonNamingPolicy.SnakeCaseLower.ConvertName(responseProperty.Name);
            fields.Add(name, CreateSelector<TEntity>(Expression.Property(parameter, property), parameter));
        }

        return fields;
    }

    private static IQueryable<TEntity> ApplySearch<TEntity>(
        IQueryable<TEntity> source, IEnumerable<Expression<Func<TEntity, object>>> fields,
        ParameterExpression parameter, string search)
    {
        var normalizedSearch = search.ToLowerInvariant();
        Expression<Func<string>> term = () => normalizedSearch;
        Expression? matches = null;
        foreach (var field in fields.Select(selector => selector.Body).Where(body => body.Type == typeof(string)))
        {
            var normalizedField = Expression.Call(field, nameof(string.ToLower), Type.EmptyTypes);
            var contains = Expression.Call(normalizedField, nameof(string.Contains), Type.EmptyTypes, term.Body);
            var hasValue = Expression.NotEqual(field, Expression.Constant(null, typeof(string)));
            var match = Expression.AndAlso(hasValue, contains);
            matches = matches is null ? match : Expression.OrElse(matches, match);
        }

        return matches is null ? source : source.Where(Expression.Lambda<Func<TEntity, bool>>(matches, parameter));
    }

    private static Expression<Func<TEntity, object>> CreateSelector<TEntity>(
        Expression property, ParameterExpression parameter) =>
        Expression.Lambda<Func<TEntity, object>>(
            property.Type.IsValueType ? Expression.Convert(property, typeof(object)) : property, parameter);

    private static readonly HashSet<string> QueryOptions = new(StringComparer.OrdinalIgnoreCase)
    {
        "search", "sort", "page", "page_size"
    };

    private static bool TryApplyFilters<TEntity>(
        IQueryable<TEntity> source,
        IQueryCollection parameters,
        IReadOnlyDictionary<string, Expression<Func<TEntity, object>>> fields,
        out IQueryable<TEntity> filtered,
        [NotNullWhen(false)] out string? invalidFilter)
    {
        filtered = source;
        invalidFilter = null;

        foreach (var (key, values) in parameters.Where(parameter => !QueryOptions.Contains(parameter.Key)))
        {
            if (values.Count != 1 || values[0] is not { } value ||
                !QueryFilter.TryParse(key, out var filter) ||
                !fields.TryGetValue(filter.Field, out var selector) ||
                filter.BuildPredicate(selector, value) is not { } predicate)
            {
                invalidFilter = key;
                return false;
            }

            filtered = filtered.Where(predicate);
        }

        return true;
    }

    private static bool TryApplySort<TEntity>(
        IQueryable<TEntity> source,
        string? sortBy,
        IReadOnlyDictionary<string, Expression<Func<TEntity, object>>> sortFields,
        IEnumerable<Expression<Func<TEntity, object>>> defaultOrder,
        [NotNullWhen(true)] out IOrderedQueryable<TEntity>? result,
        out string? invalidField)
    {
        result = null;
        invalidField = null;
        IOrderedQueryable<TEntity>? ordered = null;
        foreach (var sort in sortBy?.Split(',', StringSplitOptions.TrimEntries) ?? [])
        {
            var descending = sort.StartsWith('-');
            var field = descending ? sort[1..] : sort;
            if (!sortFields.TryGetValue(field, out var selector))
            {
                invalidField = sort;
                return false;
            }

            if (ordered is null)
                ordered = descending ? source.OrderByDescending(selector) : source.OrderBy(selector);
            else
                ordered = descending ? ordered.ThenByDescending(selector) : ordered.ThenBy(selector);
        }

        foreach (var key in defaultOrder)
            ordered = ordered is null ? source.OrderBy(key) : ordered.ThenBy(key);

        result = ordered ?? throw new InvalidOperationException("Pagination requires a stable sort order.");
        return true;
    }

    private readonly record struct QueryFilter(string Field, ExpressionType Comparison)
    {
        public static bool TryParse(string key, out QueryFilter filter)
        {
            filter = default;
            var bracket = key.IndexOf('[');
            if (bracket < 0)
            {
                filter = new(key, ExpressionType.Equal);
                return true;
            }

            if (bracket == 0 || !key.EndsWith(']'))
                return false;

            var operation = key[(bracket + 1)..^1].ToLowerInvariant();
            var comparison = operation switch
            {
                "eq" => ExpressionType.Equal,
                "ne" => ExpressionType.NotEqual,
                "gt" => ExpressionType.GreaterThan,
                "gte" => ExpressionType.GreaterThanOrEqual,
                "lt" => ExpressionType.LessThan,
                "lte" => ExpressionType.LessThanOrEqual,
                _ => (ExpressionType?)null
            };

            if (comparison is null)
                return false;

            filter = new(key[..bracket], comparison.Value);
            return true;
        }

        public Expression<Func<TEntity, bool>>? BuildPredicate<TEntity>(
            Expression<Func<TEntity, object>> selector, string value)
        {
            // The allowlist uses object so it can hold selectors for different property types.
            var property = selector.Body;
            if (property is UnaryExpression { NodeType: ExpressionType.Convert } boxing &&
                boxing.Type == typeof(object))
            {
                property = boxing.Operand;
            }

            var valueType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;
            var converter = TypeDescriptor.GetConverter(valueType);
            if (!converter.CanConvertFrom(typeof(string)))
                return null;

            try
            {
                var typedValue = converter.ConvertFromInvariantString(value);
                // EF Core can use a SQL parameter when the expression captures the value.
                Expression<Func<object?>> capturedValue = () => typedValue;
                var operand = Expression.Convert(capturedValue.Body, property.Type);
                var comparison = Expression.MakeBinary(Comparison, property, operand);
                return Expression.Lambda<Func<TEntity, bool>>(comparison, selector.Parameters);
            }
            catch (Exception exception) when (exception is ArgumentException or FormatException
                or InvalidOperationException or NotSupportedException or OverflowException)
            {
                return null;
            }
        }
    }
}
