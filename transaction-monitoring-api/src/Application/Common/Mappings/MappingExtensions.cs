using transaction_monitoring_api.Application.Common.Models;

namespace transaction_monitoring_api.Application.Common.Mappings;

public static class MappingExtensions
{
    /// <summary>
    /// Projects <paramref name="source"/> to <typeparamref name="TDestination"/> via
    /// AutoMapper and materialises a single page of results.
    /// </summary>
    public static Task<PaginatedList<TDestination>> PaginatedListAsync<TDestination>(
        this IQueryable<TDestination> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
        where TDestination : class
        => PaginatedList<TDestination>.CreateAsync(source, pageNumber, pageSize, cancellationToken);
}
