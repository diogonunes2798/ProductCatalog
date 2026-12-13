using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Api.Contracts.Products;

public sealed record ProductQuery
{
    [Range(1, 1_000_000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 10;

    [MaxLength(512)]
    public string? Name { get; init; }
}